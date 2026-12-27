using QuickTools.Windows.Handlers.GoogleSheetPasswordManagerhandlers;

namespace QuickTools.Windows.Handlers
{
    public static class HandlerRegistry
    {
        public static void RegisterAll(UIntPtr window)
        {
            WebUIBinding.BindAsyncFunction(window, "GoogleSheetPasswordManagerHandler_GetAll",
                GoogleSheetPasswordManagerHandler.GetAll,
                AppJsonContext.Default.WebUIResponseListGoogleSheetPasswordModel);

            // WebUIBinding.BindAsyncFunction(window, "SearchApps",
            //     ApplicationHandlers.SearchApps,
            //     AppJsonContext.Default.WebUIResponseListApplicationInfo);
            //
            // WebUIBinding.BindAsyncFunction(window, "FindExecutable",
            //     ApplicationHandlers.FindExecutable,
            //     AppJsonContext.Default.WebUIResponseString);
            //
            // WebUIBinding.BindAsyncFunction(window, "FindUserFiles",
            //     ApplicationHandlers.FindUserFiles,
            //     AppJsonContext.Default.WebUIResponseListString);
            //
            // WebUIBinding.BindAsyncFunction(window, "FindServices",
            //     ApplicationHandlers.FindServices,
            //     AppJsonContext.Default.WebUIResponseListString);
            //
            // WebUIBinding.BindAsyncFunction(window, "Detect",
            //     PackageManagerHandlers.Detect,
            //     AppJsonContext.Default.WebUIResponseListString);
            //
            // WebUIBinding.BindAsyncFunction(window, "GetInstalledPackages",
            //     PackageManagerHandlers.GetInstalledPackages,
            //     AppJsonContext.Default.WebUIResponseListString);
            //
            // WebUIBinding.BindAsyncFunction(window, "FindRemainingFiles",
            //     SystemCleanerHandlers.FindRemainingFiles,
            //     AppJsonContext.Default.WebUIResponseListString);
            //
            // WebUIBinding.BindAsyncFunction(window, "FindAllFiles",
            //     SystemCleanerHandlers.FindAllFiles,
            //     AppJsonContext.Default.WebUIResponseListString);
            //
            // WebUIBinding.BindAsyncFunction(window, "GetOperatingSystem",
            //     SystemInfoHandlers.GetOperatingSystem,
            //     AppJsonContext.Default.WebUIResponseLinuxInfo);
            //
            // WebUIBinding.BindAsyncFunction(window, "RequestRootPermission",
            //     SystemInfoHandlers.RequestRootPermission,
            //     AppJsonContext.Default.WebUIResponseBoolean);
        }
    }
}