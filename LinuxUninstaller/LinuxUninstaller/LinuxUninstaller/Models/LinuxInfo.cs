namespace LinuxUninstaller.Models
{
    public class LinuxInfo
    {
        public string Distribution { get; set; } = "";
        public string Version { get; set; } = "";
        public string Architecture { get; set; } = "";
        public string Kernel { get; set; } = "";

        public List<string> PackageManagers { get; set; } = new();
    }
}