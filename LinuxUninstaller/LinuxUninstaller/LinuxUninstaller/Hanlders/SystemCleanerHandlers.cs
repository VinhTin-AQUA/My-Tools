using LinuxUninstaller.Core;
using LinuxUninstaller.DTOs.ApplicationDtos;
using LinuxUninstaller.DTOs.SystemCleanerDtos;
using LinuxUninstaller.Modules;

namespace LinuxUninstaller.Hanlders
{
    public static class SystemCleanerHandlers
    {
        public static Task<WebUIResponse<List<string>>> FindRemainingFiles(
            UIntPtr window,
            UIntPtr event_type,
            IntPtr element,
            UIntPtr event_number,
            UIntPtr bind_id)
        {
            const string action = "FindRemainingFiles";

            var request = WebUIHandler.ReadRequest<ApplicationRequestDto>(
                window,
                event_number,
                AppJsonContext.Default.ApplicationRequestDto);

            if (request == null || string.IsNullOrWhiteSpace(request.AppName))
            {
                return Task.FromResult(
                    WebUIHandler.CreateErrorResponse<List<string>>(action, "AppName is required."));
            }

            var files = SystemCleaner.FindRemainingFiles(request.AppName);
            return Task.FromResult(WebUIHandler.CreateResponse(action, files));
        }

        public static Task<WebUIResponse<List<string>>> FindAllFiles(
            UIntPtr window,
            UIntPtr event_type,
            IntPtr element,
            UIntPtr event_number,
            UIntPtr bind_id)
        {
            const string action = "FindAllFiles";

            var request = WebUIHandler.ReadRequest<FindAllFilesRequestDto>(
                window,
                event_number,
                AppJsonContext.Default.FindAllFilesRequestDto);

            if (request == null || string.IsNullOrWhiteSpace(request.Keyword))
            {
                return Task.FromResult(
                    WebUIHandler.CreateErrorResponse<List<string>>(action, "Keyword is required."));
            }

            var timeoutSeconds = Math.Clamp(request.TimeoutSeconds, 1, 600);
            var files = SystemCleaner.FindAllFiles(request.Keyword, timeoutSeconds);
            return Task.FromResult(WebUIHandler.CreateResponse(action, files));
        }
    }
}
