namespace LinuxUninstaller.DTOs.SystemCleanerDtos
{
    public class FindAllFilesRequestDto
    {
        public string Keyword { get; set; } = "";
        public int TimeoutSeconds { get; set; } = 120;
    }
}
