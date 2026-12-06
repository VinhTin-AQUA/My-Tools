using System.Text.Json.Serialization.Metadata;
using LinuxUninstaller.Core;
using LinuxUninstaller.DTOs.ApplicationDtos;
using LinuxUninstaller.Models;
using LinuxUninstaller.Modules;
using WebUISharp;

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
            var request = ReadRequest<ApplicationRequestDto>(window, event_number,
                AppJsonContext.Default.ApplicationRequestDto);

            if (request == null)
            {
                return CreateErrorResponse<List<ApplicationInfo>>(action,
                    "Invalid request or API URL is not configured.");
            }

            var apps = await ApplicationScanner.GetInstalledApplications(request.AppName);
            return CreateResponse(action, apps);
        }

        private static T? ReadRequest<T>(
            UIntPtr window,
            UIntPtr eventNumber,
            JsonTypeInfo<T> typeInfo)
            where T : class
        {
            var dataPtr = WebUI.InterfaceGetStringAt(
                window,
                eventNumber,
                UIntPtr.Zero);

            var jsonData = WebUI.PtrToString(dataPtr);

            return JsonHelper.Deserialize(jsonData, typeInfo);
        }

        private static WebUIResponse<T> CreateResponse<T>(string action, T? data, bool success = true, string description = "")
        {
            return new WebUIResponse<T>
            {
                Action = action,
                Title = action,
                Description = description,
                Success = success,
                Data = data
            };
        }

        private static WebUIResponse<T> CreateErrorResponse<T>(
            string action,
            string description)
        {
            return CreateResponse<T>(
                action,
                default,
                false,
                description);
        }
    }
}
