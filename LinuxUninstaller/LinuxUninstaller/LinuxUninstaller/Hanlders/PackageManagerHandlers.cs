using LinuxUninstaller.Core;
using LinuxUninstaller.DTOs.PackageManagerDtos;
using LinuxUninstaller.Modules;

namespace LinuxUninstaller.Hanlders
{
    public static class PackageManagerHandlers
    {
        public static async Task<WebUIResponse<List<string>>> Detect(
            UIntPtr window,
            UIntPtr event_type,
            IntPtr element,
            UIntPtr event_number,
            UIntPtr bind_id)
        {
            const string action = "Detect";

            var managers = await PackageManager.Detect();
            return WebUIHandler.CreateResponse(action, managers);
        }

        public static async Task<WebUIResponse<List<string>>> GetInstalledPackages(
            UIntPtr window,
            UIntPtr event_type,
            IntPtr element,
            UIntPtr event_number,
            UIntPtr bind_id)
        {
            const string action = "GetInstalledPackages";

            var request = WebUIHandler.ReadRequest<PackageManagerRequestDto>(
                window,
                event_number,
                AppJsonContext.Default.PackageManagerRequestDto);

            if (request == null || string.IsNullOrWhiteSpace(request.Manager))
            {
                return WebUIHandler.CreateErrorResponse<List<string>>(action, "Manager is required.");
            }

            var packages = await PackageManager.GetInstalledPackages(request.Manager);
            return WebUIHandler.CreateResponse(action, packages);
        }
    }
}
