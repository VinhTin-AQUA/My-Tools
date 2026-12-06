using LinuxUninstaller.Core;
using LinuxUninstaller.DTOs.ApplicationDtos;
using LinuxUninstaller.Models;
using LinuxUninstaller.Modules;

namespace LinuxUninstaller.Hanlders
{
    public static class ApplicationHandlers
    {
        public static async Task<WebUIResponse<List<ApplicationInfo>>> SearchApps(
            UIntPtr window,
            UIntPtr event_type,
            IntPtr element,
            UIntPtr event_number,
            UIntPtr bind_id)
        {
            const string action = "SearchApps";

            // get request object from client
            var request = WebUIHandler.ReadRequest<ApplicationRequestDto>(
                window,
                event_number,
                AppJsonContext.Default.ApplicationRequestDto);

            if (request == null)
            {
                return WebUIHandler.CreateErrorResponse<List<ApplicationInfo>>(action,
                    "Invalid request or API URL is not configured.");
            }

            var apps = await ApplicationScanner.GetInstalledApplications(request.AppName);
            return WebUIHandler.CreateResponse(action, apps);
        }

        public static async Task<WebUIResponse<string>> FindExecutable(
            UIntPtr window,
            UIntPtr event_type,
            IntPtr element,
            UIntPtr event_number,
            UIntPtr bind_id)
        {
            const string action = "FindExecutable";

            var request = WebUIHandler.ReadRequest<ApplicationRequestDto>(
                window,
                event_number,
                AppJsonContext.Default.ApplicationRequestDto);

            if (request == null || string.IsNullOrWhiteSpace(request.AppName))
            {
                return WebUIHandler.CreateErrorResponse<string>(action, "AppName is required.");
            }

            var path = await ApplicationScanner.FindExecutable(request.AppName);
            return WebUIHandler.CreateResponse(action, path);
        }

        public static Task<WebUIResponse<List<string>>> FindUserFiles(
            UIntPtr window,
            UIntPtr event_type,
            IntPtr element,
            UIntPtr event_number,
            UIntPtr bind_id)
        {
            const string action = "FindUserFiles";

            var request = WebUIHandler.ReadRequest<ApplicationRequestDto>(
                window,
                event_number,
                AppJsonContext.Default.ApplicationRequestDto);

            if (request == null || string.IsNullOrWhiteSpace(request.AppName))
            {
                return Task.FromResult(
                    WebUIHandler.CreateErrorResponse<List<string>>(action, "AppName is required."));
            }

            var files = ApplicationScanner.FindUserFiles(request.AppName);
            return Task.FromResult(WebUIHandler.CreateResponse(action, files));
        }

        public static async Task<WebUIResponse<List<string>>> FindServices(
            UIntPtr window,
            UIntPtr event_type,
            IntPtr element,
            UIntPtr event_number,
            UIntPtr bind_id)
        {
            const string action = "FindServices";

            var request = WebUIHandler.ReadRequest<ApplicationRequestDto>(
                window,
                event_number,
                AppJsonContext.Default.ApplicationRequestDto);

            if (request == null || string.IsNullOrWhiteSpace(request.AppName))
            {
                return WebUIHandler.CreateErrorResponse<List<string>>(action, "AppName is required.");
            }

            var services = await ApplicationScanner.FindServices(request.AppName);
            return WebUIHandler.CreateResponse(action, services);
        }
    }
}
