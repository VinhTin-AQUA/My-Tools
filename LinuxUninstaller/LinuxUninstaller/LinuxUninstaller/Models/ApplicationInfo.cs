namespace LinuxUninstaller.Models
{
    public class ApplicationInfo
    {
        public string Name { get; set; } = "";
        public string PackageName { get; set; } = "";
        public string? Version { get; set; }
        public string? Description { get; set; }
        public string? Publisher { get; set; }
        public string PackageManager { get; set; } = "";
        public string? Architecture { get; set; }
        public DateTime? InstallDate { get; set; }
        public string? InstallLocation { get; set; }
        public long? Size { get; set; }
        public bool? IsSystemPackage { get; set; }
    }
}