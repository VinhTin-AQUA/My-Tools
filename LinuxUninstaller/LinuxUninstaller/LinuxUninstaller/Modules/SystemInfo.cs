using System.Diagnostics;
using LinuxUninstaller.Models;

namespace LinuxUninstaller.Modules
{
    public static class SystemInfo
    {
        // Kiểm tra hệ điều hành
        public static bool IsLinux()
        {
            return OperatingSystem.IsLinux();
        }

        // Lấy thông tin hệ điều hành
        public static async Task<LinuxInfo> GetOperatingSystem()
        {
            var info = new LinuxInfo();
            if (!File.Exists("/etc/os-release"))
                return info;

            foreach (var line in File.ReadAllLines("/etc/os-release"))
            {
                var parts = line.Split('=', 2);
                if (parts.Length != 2)
                    continue;

                var value = parts[1].Trim('"');
                switch (parts[0])
                {
                    case "ID":
                        info.Distribution = value;
                        break;

                    case "VERSION_ID":
                        info.Version = value;
                        break;
                }
            }

            info.Architecture = await Run("uname", "-m");
            info.Kernel = await Run("uname", "-r");
            return info;
        }

        // Kiểm tra lệnh có tồn tại không
        public static async Task<bool> CommandExists(string command)
        {
            var r = await Run("which", command) != "";
            return r;
        }

        // Chạy lệnh Linux và lấy kết quả
        public static async Task<string> Run(string command, params string[] args)
        {
            try
            {
                using var process = new Process();
                process.StartInfo = new ProcessStartInfo
                {
                    FileName = command,
                    UseShellExecute = false,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    CreateNoWindow = true
                };

                foreach (var arg in args)
                    process.StartInfo.ArgumentList.Add(arg);

                process.Start();
                string output = await process.StandardOutput.ReadToEndAsync();
                process.WaitForExit(10000);
                return process.HasExited && process.ExitCode == 0 ? output.Trim() : "";
            }
            catch
            {
                return "";
            }
        }
        
        public static async Task<bool> RequestRootPermission()
        {
            try
            {
                var psi = new ProcessStartInfo
                {
                    FileName = "sudo",
                    UseShellExecute = false
                };

                psi.ArgumentList.Add("-v");
                using var process = Process.Start(psi);
                if (process == null)
                    return false;

                await process.WaitForExitAsync();
                return process.ExitCode == 0;
            }
            catch
            {
                return false;
            }
        }
    }
}