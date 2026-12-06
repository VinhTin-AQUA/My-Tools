namespace LinuxUninstaller.Modules
{
    public static class PackageManager
    {
        // Danh sách package manager có trên hệ thống
        public static async Task<List<string>> Detect()
        {
            string[] managers =
            {
                "apt",
                "dnf",
                "yum",
                "pacman",
                "zypper",
                "snap",
                "flatpak",
                "apk"
            };

            var results = await Task.WhenAll(
                managers.Select(async manager => new
                {
                    Manager = manager,
                    Exists = await SystemInfo.CommandExists(manager)
                })
            );

            return results
                .Where(x => x.Exists)
                .Select(x => x.Manager)
                .ToList();
        }

        // Lấy danh sách ứng dụng đã cài
        public static async Task<List<string>> GetInstalledPackages(string manager)
        {
            string output = manager switch
            {
                "apt" => await SystemInfo.Run("dpkg-query", "-W", "-f=${binary:Package}\\n"),
                "dnf" or "yum" => await SystemInfo.Run("rpm", "-qa"),
                "pacman" => await SystemInfo.Run("pacman", "-Qq"),
                "snap" => await SystemInfo.Run("snap", "list"),
                "flatpak" => await SystemInfo.Run("flatpak", "list", "--app", "--columns=application"),
                "zypper" => await SystemInfo.Run("rpm", "-qa"),
                "apk" => await SystemInfo.Run("apk", "info"),
                _ => ""
            };

            return output
                .Split('\n', StringSplitOptions.RemoveEmptyEntries)
                .Select(x => x.Trim())
                .ToList();
        }

        // Kiểm tra ứng dụng có được cài bằng package manager không
        public static async Task<bool> IsInstalled(string manager, string package)
        {
            string output = manager switch
            {
                "apt" => await SystemInfo.Run("dpkg-query", "-W", "-f=${binary:Package}", package),
                "snap" => await SystemInfo.Run("snap", "list", package),
                "flatpak" => await SystemInfo.Run("flatpak", "info", package),
                "dnf" or "yum" or "zypper" => await SystemInfo.Run("rpm", "-q", package),
                "pacman" => await SystemInfo.Run("pacman", "-Q", package),
                "apk" => await SystemInfo.Run("apk", "info", package),
                _ => ""
            };

            return output != "";
        }
    }
}