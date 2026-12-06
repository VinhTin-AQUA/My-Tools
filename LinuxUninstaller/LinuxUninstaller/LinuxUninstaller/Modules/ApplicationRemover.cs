namespace LinuxUninstaller.Modules
{
    public static class ApplicationRemover
    {
        public static async Task<bool> Remove(string app, string manager, bool dryRun = true)
        {
            if (dryRun)
            {
                Console.WriteLine($"[DRY RUN] Remove {app} using {manager}");
                return true;
            }

            string command;
            string[] args;

            switch (manager)
            {
                case "apt":
                    command = "apt-get";
                    args = new[] { "purge", "-y", "--", app };
                    break;

                case "snap":
                    command = "snap";
                    args = new[] { "remove", "--purge", app };
                    break;

                case "flatpak":
                    command = "flatpak";
                    args = new[] {
                        "uninstall", "--delete-data", app
                    };
                    break;

                case "dnf":
                    command = "dnf";
                    args = new[] { "remove", "-y", app };
                    break;

                case "yum":
                    command = "yum";
                    args = new[] { "remove", "-y", app };
                    break;

                case "pacman":
                    command = "pacman";
                    args = new[] { "-R", "--", app };
                    break;

                case "zypper":
                    command = "zypper";
                    args = new[] {
                        "--non-interactive", "remove", app
                    };
                    break;

                case "apk":
                    command = "apk";
                    args = new[] { "del", app };
                    break;

                default:
                    return false;
            }

            var sudoArgs = new List<string> { command };
            sudoArgs.AddRange(args);

            string output = await SystemInfo.Run("sudo", sudoArgs.ToArray());

            return output != "";
        }
    }
}