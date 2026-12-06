using LinuxUninstaller.Core;
using LinuxUninstaller.Models;
using LinuxUninstaller.Modules;

namespace LinuxUninstaller.Hanlders
{
    public static class SystemInfoHandlers
    {
        public static async Task<WebUIResponse<LinuxInfo>> GetOperatingSystem(
            UIntPtr window,
            UIntPtr event_type,
            IntPtr element,
            UIntPtr event_number,
            UIntPtr bind_id)
        {
            const string action = "GetOperatingSystem";

            var info = await SystemInfo.GetOperatingSystem();
            return WebUIHandler.CreateResponse(action, info);
        }

        public static async Task<WebUIResponse<bool>> RequestRootPermission(
            UIntPtr window,
            UIntPtr event_type,
            IntPtr element,
            UIntPtr event_number,
            UIntPtr bind_id)
        {
            const string action = "RequestRootPermission";

            var granted = await SystemInfo.RequestRootPermission();
            return WebUIHandler.CreateResponse(action, granted);
        }
    }
}
