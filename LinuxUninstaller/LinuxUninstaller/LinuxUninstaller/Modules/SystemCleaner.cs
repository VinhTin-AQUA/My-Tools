using System.Diagnostics;

namespace LinuxUninstaller.Modules
{
    public static class SystemCleaner
    {
        // Dọn dependency không còn cần thiết
        public static async Task<bool> RemoveUnusedDependencies(string manager, bool dryRun = true)
        {
            string command;
            string[] args;

            switch (manager)
            {
                case "apt":
                    command = "apt-get";
                    args = new[] { "autoremove", "--purge", "-y" };
                    break;

                case "dnf":
                    command = "dnf";
                    args = new[] { "autoremove", "-y" };
                    break;

                default:
                    return false;
            }

            if (dryRun)
            {
                Console.WriteLine($"[DRY RUN] {command} {string.Join(" ", args)}");
                return true;
            }

            var sudoArgs = new[] { command }.Concat(args).ToArray();

            // Chỉ chạy sau khi đã xem xét danh sách dependency.
            var r = await SystemInfo.Run("sudo", sudoArgs) != "";
            return r;
        }

        // Kiểm tra ứng dụng còn executable không
        public static async Task<bool> VerifyExecutableRemoved(string app)
        {
            var r = await ApplicationScanner.FindExecutable(app) == "";
            return r;
        }

        // Kiểm tra ứng dụng còn package không
        public static async Task<bool> VerifyPackageRemoved(string app, string manager)
        {
            var r = await PackageManager.IsInstalled(manager, app);;
            return !r;
        }

        // Quét các tệp có tên liên quan trong các thư mục hệ thống
        public static List<string> FindRemainingFiles(string app)
        {
            string[] roots =
            {
                "/etc",
                "/opt",
                "/usr/local",
                "/var/lib"
            };

            var results = new List<string>();

            foreach (var root in roots)
            {
                if (!Directory.Exists(root))
                    continue;

                try
                {
                    results.AddRange(
                        Directory.EnumerateFileSystemEntries(
                                root, "*", SearchOption.TopDirectoryOnly)
                            .Where(x => Path.GetFileName(x).Contains(
                                app,
                                StringComparison.OrdinalIgnoreCase)));
                }
                catch
                {
                    // Bỏ qua thư mục không có quyền truy cập.
                }
            }

            return results;
        }
        
        // Tìm toàn bộ file và thư mục có tên chứa từ khóa trên toàn hệ thống
        public static List<string> FindAllFiles(string keyword, int timeoutSeconds = 120)
        {
            var results = new List<string>();

            if (string.IsNullOrWhiteSpace(keyword))
                return results;

            var startInfo = new ProcessStartInfo
            {
                FileName = "sudo",
                UseShellExecute = false,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                CreateNoWindow = true
            };

            startInfo.ArgumentList.Add("-n");
            startInfo.ArgumentList.Add("find");
            startInfo.ArgumentList.Add("/");
            startInfo.ArgumentList.Add("-xdev");

            startInfo.ArgumentList.Add("(");
            startInfo.ArgumentList.Add("-name");
            startInfo.ArgumentList.Add("node_modules");
            startInfo.ArgumentList.Add("-o");
            startInfo.ArgumentList.Add("-name");
            startInfo.ArgumentList.Add(".git");
            startInfo.ArgumentList.Add("-o");
            startInfo.ArgumentList.Add("-name");
            startInfo.ArgumentList.Add(".cache");
            startInfo.ArgumentList.Add("-o");
            startInfo.ArgumentList.Add("-path");
            startInfo.ArgumentList.Add("/timeshift");
            startInfo.ArgumentList.Add(")");

            startInfo.ArgumentList.Add("-prune");
            startInfo.ArgumentList.Add("-o");
            startInfo.ArgumentList.Add("-iname");
            startInfo.ArgumentList.Add($"*{keyword}*");
            startInfo.ArgumentList.Add("-print");

            using var process = new Process { StartInfo = startInfo };

            try
            {
                process.Start();

                var outputTask = process.StandardOutput.ReadToEndAsync();
                var errorTask = process.StandardError.ReadToEndAsync();

                using var cts = new CancellationTokenSource(
                    TimeSpan.FromSeconds(timeoutSeconds));

                process.WaitForExitAsync(cts.Token).GetAwaiter().GetResult();

                var output = outputTask.GetAwaiter().GetResult();

                results = output
                    .Split('\n', StringSplitOptions.RemoveEmptyEntries)
                    .Select(path => path.Trim())
                    .Where(path => !string.IsNullOrWhiteSpace(path))
                    .ToList();
            }
            catch (OperationCanceledException)
            {
                if (!process.HasExited)
                    process.Kill(entireProcessTree: true);
            }
            catch (Exception exception) 
            {
                // Có thể ghi log lỗi tại đây.
                Console.WriteLine(exception.Message);
            }

            return results;
        }
    }
}