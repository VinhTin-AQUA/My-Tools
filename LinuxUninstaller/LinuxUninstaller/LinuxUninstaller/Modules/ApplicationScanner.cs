using LinuxUninstaller.Models;

namespace LinuxUninstaller.Modules
{
    public static class ApplicationScanner
    {
        private static readonly Lazy<string[]> SearchDirectories = new(BuildSearchDirectories);

        // Tìm executable
        public static Task<string> FindExecutable(string app)
        {
            return Task.FromResult(FindExecutablePath(app));
        }

        private static string FindExecutablePath(string app)
        {
            if (string.IsNullOrWhiteSpace(app))
                return "";

            // Người dùng truyền đường dẫn tuyệt đối / tương đối.
            if (app.Contains(Path.DirectorySeparatorChar) || app.Contains(Path.AltDirectorySeparatorChar))
                return IsExecutable(app) ? Path.GetFullPath(app) : "";

            foreach (var directory in SearchDirectories.Value)
            {
                var candidate = Path.Combine(directory, app);
                if (IsExecutable(candidate))
                    return candidate;
            }

            return "";
        }

        /// <summary>
        ///     Các thư mục có thể chứa executable.
        ///     PATH của app GUI không có các thư mục do shell (.bashrc) thêm vào,
        ///     nên phải tự bổ sung các vị trí phổ biến: nvm, fnm, cargo, pyenv, flatpak, snap...
        /// </summary>
        private static string[] BuildSearchDirectories()
        {
            var home = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);

            var directories = new List<string>();

            var path = Environment.GetEnvironmentVariable("PATH");
            if (!string.IsNullOrWhiteSpace(path))
            {
                directories.AddRange(
                    path.Split(Path.PathSeparator, StringSplitOptions.RemoveEmptyEntries));
            }

            directories.AddRange(new[]
            {
                "/snap/bin",
                "/var/lib/flatpak/exports/bin",
                "/usr/local/bin",
                Path.Combine(home, ".local", "bin"),
                Path.Combine(home, ".local", "share", "flatpak", "exports", "bin"),
                Path.Combine(home, "bin"),
                Path.Combine(home, ".cargo", "bin"),
                Path.Combine(home, ".pyenv", "shims"),
                Path.Combine(home, ".volta", "bin")
            });

            directories.AddRange(
                GetChildDirectories(Path.Combine(home, ".nvm", "versions", "node"), "bin"));

            directories.AddRange(
                GetChildDirectories(Path.Combine(home, ".fnm", "node-versions"), "installation/bin"));

            return directories
                .Where(Directory.Exists)
                .Distinct(StringComparer.Ordinal)
                .ToArray();
        }

        private static IEnumerable<string> GetChildDirectories(string root, string relativePath)
        {
            if (!Directory.Exists(root))
                return Array.Empty<string>();

            try
            {
                return Directory
                    .GetDirectories(root, "*", SearchOption.TopDirectoryOnly)
                    .Select(version => Path.Combine(version, relativePath))
                    .Where(Directory.Exists);
            }
            catch
            {
                return Array.Empty<string>();
            }
        }

        private static bool IsExecutable(string path)
        {
            try
            {
                if (!File.Exists(path))
                    return false;

                if (OperatingSystem.IsWindows())
                    return false;

                var mode = File.GetUnixFileMode(path);
                return (mode & (UnixFileMode.UserExecute
                    | UnixFileMode.GroupExecute
                    | UnixFileMode.OtherExecute)) != 0;
            }
            catch
            {
                return false;
            }
        }

        // Kiểm tra package manager nào đã cài ứng dụng
        public static async Task<List<string>> FindInstallationMethods(string app)
        {
            var managers = await PackageManager.Detect();

            var results = await Task.WhenAll(
                managers.Select(async manager => new
                {
                    Manager = manager,
                    Installed = await PackageManager.IsInstalled(manager, app)
                })
            );

            return results
                .Where(x => x.Installed)
                .Select(x => x.Manager)
                .ToList();
        }

        // Tìm các thư mục dữ liệu phổ biến trong Home
        public static List<string> FindUserFiles(string app)
        {
            string home = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);

            string[] directories =
            {
                ".config",
                ".cache",
                ".local/share",
                ".local/state"
            };

            var results = new List<string>();
            foreach (var directory in directories)
            {
                string path = Path.Combine(home, directory);

                if (!Directory.Exists(path))
                    continue;

                results.AddRange(
                    Directory.GetFileSystemEntries(path)
                        .Where(x => Path.GetFileName(x)
                            .Contains(app,
                                StringComparison.OrdinalIgnoreCase)));
            }

            return results;
        }

        // Tìm service có tên liên quan
        public static async Task<List<string>> FindServices(string app)
        {
            string output = await SystemInfo.Run(
                "systemctl", "list-unit-files",
                "--type=service", "--no-legend");

            return output.Split('\n', StringSplitOptions.RemoveEmptyEntries)
                .Where(x => x.Contains(app, StringComparison.OrdinalIgnoreCase))
                .Select(x => x.Split(' ', StringSplitOptions.RemoveEmptyEntries)[0])
                .ToList();
        }

        public static async Task<List<ApplicationInfo>> GetInstalledApplications(string? appName = null)
        {
            var applications = new List<ApplicationInfo>();
            
            // APT / DPKG
            var dpkgOutput = await SystemInfo.Run(
                "dpkg-query",
                "-W",
                "-f=${binary:Package}\t${Version}\t${Architecture}\t${Maintainer}\t${Installed-Size}\t${db:Status-Abbrev}\t${binary:Synopsis}\n"
            );

            // Đọc log cài đặt DPKG một lần
            var installDates = new Dictionary<string, DateTime>(StringComparer.OrdinalIgnoreCase);
            var logFiles = new List<string> { "/var/log/dpkg.log" };

            if (Directory.Exists("/var/log"))
            {
                logFiles.AddRange(Directory.GetFiles(
                    "/var/log",
                    "dpkg.log.*"
                ));
            }

            foreach (var logFile in logFiles)
            {
                try
                {
                    foreach (var line in File.ReadLines(logFile))
                    {
                        var parts = line.Split(' ', 4);
                        if (parts.Length < 4 || parts[2] != "install")
                            continue;

                        if (DateTime.TryParse(parts[0] + " " + parts[1], out var date))
                        {
                            installDates[parts[3].Split(' ')[0]] = date;
                        }
                    }
                }
                catch
                {
                }
            }

            foreach (var line in dpkgOutput.Split('\n',
                         StringSplitOptions.RemoveEmptyEntries))
            {
                var fields = line.Split('\t');
                if (fields.Length < 7 || !fields[5].StartsWith("ii"))
                    continue;

                var package = fields[0];
                var app = new ApplicationInfo
                {
                    Name = package,
                    PackageName = package,
                    Version = fields[1],
                    Architecture = fields[2],
                    Publisher = fields[3],
                    Size = long.TryParse(fields[4], out var size)
                        ? size * 1024
                        : null,
                    IsSystemPackage = true,
                    PackageManager = "apt",
                    Description = fields[6],
                    InstallDate = installDates.GetValueOrDefault(package)
                };
                applications.Add(app);
            }

            // Flatpak
            var flatpakOutput = await SystemInfo.Run(
                "flatpak",
                "list",
                "--columns=application,name,version,arch,branch,origin,installation,size"
            );

            foreach (var line in flatpakOutput.Split('\n', StringSplitOptions.RemoveEmptyEntries))
            {
                var fields = line.Split('\t');
                if (fields.Length < 8)
                    continue;

                var app = new ApplicationInfo
                {
                    PackageName = fields[0],
                    Name = fields[1],
                    Version = fields[2],
                    Architecture = fields[3],
                    Publisher = fields[5],
                    PackageManager = "flatpak",
                    InstallLocation = fields[6],
                    Size = long.TryParse(fields[7], out var size)
                        ? size
                        : null,
                    IsSystemPackage = fields[6].Equals("system", StringComparison.OrdinalIgnoreCase)
                };

                applications.Add(app);
            }

            // Snap
            var snapOutput = await SystemInfo.Run("snap", "list");

            foreach (var line in snapOutput.Split('\n', StringSplitOptions.RemoveEmptyEntries).Skip(1))
            {
                var fields = System.Text.RegularExpressions.Regex.Split(line.Trim(), @"\s+");
                if (fields.Length < 6)
                    continue;

                var app = new ApplicationInfo
                {
                    Name = fields[0],
                    PackageName = fields[0],
                    Version = fields[1],
                    Publisher = fields[4],
                    PackageManager = "snap",
                    Architecture = fields[5],
                    InstallLocation = $"/snap/{fields[0]}",
                    IsSystemPackage = false
                };

                applications.Add(app);
            }
            
            if (appName == null && string.IsNullOrEmpty(appName))
                return applications;

            return applications
                .Where(x => x.Name.Contains(appName, StringComparison.OrdinalIgnoreCase))
                .GroupBy(x => $"{x.PackageManager}:{x.PackageName}", StringComparer.OrdinalIgnoreCase)
                .Select(x => x.First())
                .OrderBy(x => x.Name)
                .ToList();
        }
    }
}