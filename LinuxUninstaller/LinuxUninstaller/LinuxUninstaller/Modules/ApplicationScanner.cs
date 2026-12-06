using LinuxUninstaller.Models;

namespace LinuxUninstaller.Modules
{
    public static class ApplicationScanner
    {
        // Tìm executable
        public static async Task<string> FindExecutable(string app)
        {
            var r = await SystemInfo.Run("which", app);
            return r;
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
            if (appName != null && string.IsNullOrWhiteSpace(appName))
                return applications;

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

                if (appName == null ||
                    app.Name.Contains(appName, StringComparison.OrdinalIgnoreCase))
                {
                    applications.Add(app);
                }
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

                if (appName == null ||
                    app.Name.Contains(appName, StringComparison.OrdinalIgnoreCase) ||
                    app.PackageName.Contains(appName, StringComparison.OrdinalIgnoreCase))
                {
                    applications.Add(app);
                }
            }

            // Snap
            var snapOutput = await SystemInfo.Run("snap", "list");

            foreach (var line in snapOutput.Split('\n',
                         StringSplitOptions.RemoveEmptyEntries).Skip(1))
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

                if (appName == null ||
                    app.Name.Contains(appName, StringComparison.OrdinalIgnoreCase))
                {
                    applications.Add(app);
                }
            }

            return applications
                .GroupBy(x => $"{x.PackageManager}:{x.PackageName}", StringComparer.OrdinalIgnoreCase)
                .Select(x => x.First())
                .OrderBy(x => x.Name)
                .ToList();
        }
    }
}