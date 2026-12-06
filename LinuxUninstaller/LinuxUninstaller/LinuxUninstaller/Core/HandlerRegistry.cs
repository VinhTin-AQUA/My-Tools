using LinuxUninstaller.Hanlders;

namespace LinuxUninstaller.Core
{
    public static class HandlerRegistry
    {
        /// <summary>
        ///     Đăng ký toàn bộ function cho phía JavaScript.
        ///     Tên function ở đây chính là tên dùng trong webui.call()/WebuiService.callJson().
        /// </summary>
        public static void RegisterAll(UIntPtr window)
        {
            WebUIBinding.BindAsyncFunction(window, "SearchApps",
                ApplicationHandlers.SearchApps,
                AppJsonContext.Default.WebUIResponseListApplicationInfo);

            WebUIBinding.BindAsyncFunction(window, "FindExecutable",
                ApplicationHandlers.FindExecutable,
                AppJsonContext.Default.WebUIResponseString);

            WebUIBinding.BindAsyncFunction(window, "FindUserFiles",
                ApplicationHandlers.FindUserFiles,
                AppJsonContext.Default.WebUIResponseListString);

            WebUIBinding.BindAsyncFunction(window, "FindServices",
                ApplicationHandlers.FindServices,
                AppJsonContext.Default.WebUIResponseListString);

            WebUIBinding.BindAsyncFunction(window, "Detect",
                PackageManagerHandlers.Detect,
                AppJsonContext.Default.WebUIResponseListString);

            WebUIBinding.BindAsyncFunction(window, "GetInstalledPackages",
                PackageManagerHandlers.GetInstalledPackages,
                AppJsonContext.Default.WebUIResponseListString);

            WebUIBinding.BindAsyncFunction(window, "FindRemainingFiles",
                SystemCleanerHandlers.FindRemainingFiles,
                AppJsonContext.Default.WebUIResponseListString);

            WebUIBinding.BindAsyncFunction(window, "FindAllFiles",
                SystemCleanerHandlers.FindAllFiles,
                AppJsonContext.Default.WebUIResponseListString);

            WebUIBinding.BindAsyncFunction(window, "GetOperatingSystem",
                SystemInfoHandlers.GetOperatingSystem,
                AppJsonContext.Default.WebUIResponseLinuxInfo);

            WebUIBinding.BindAsyncFunction(window, "RequestRootPermission",
                SystemInfoHandlers.RequestRootPermission,
                AppJsonContext.Default.WebUIResponseBoolean);
        }
    }
}
