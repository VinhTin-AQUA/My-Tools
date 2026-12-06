using LinuxUninstaller.Core;
using LinuxUninstaller.Hanlders;
using LinuxUninstaller.Modules;
using WebUISharp;

namespace LinuxUninstaller;

class Program
{
    static async Task Main(string[] args)
    {
        const string actionSearcApps = "SearchApps";
        
        // create window
        var window = WebUI.NewWindow();
        
        WebUIBinding.BindAsyncFunction(window, actionSearcApps,
            ApplicationHandlers.SearchApps,
            AppJsonContext.Default.WebUIResponseListApplicationInfo);
        
        // WebUIBinder.BindAsyncFunctionWithNullValue(window, "libcaesiumCompressImage", LibcaesiumHandler.CompressImage);
        //     
        // WebUIBinder.Bind(window, "openFolder", FolderHandler.OpenFolder);
        
        WebUI.SetConfig(WebuiConfig.asynchronous_response, true);
        WebUI.SetEventBlocking(window, false);
        
        // Set root folder
        string rootPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
        WebUI.SetRootFolder(window, rootPath);
        WebUI.SetMinimumSize(window, 1000, 600);
        WebUI.SetSize(window, 1000, 600);
        WebUI.SetCenter(window);
        Console.WriteLine($"Root folder set to: {rootPath}");
            
        // Show window
        // WebUIManager.Show(window, "/wwwroot/index.html");
        WebUI.Show(window, "index.html");

        // Wait
        WebUI.Wait();
        
        // if (!SystemInfo.IsLinux())
        // {
        //     Console.WriteLine("Operating system is not Linux.");
        //     return;
        // }
        //
        // // 1. Kiểm tra hệ điều hành
        // var os = SystemInfo.GetOperatingSystem();
        //
        // Console.WriteLine($"Distro: {os.Distribution}");
        // Console.WriteLine($"Version: {os.Version}");
        // Console.WriteLine($"Kernel: {os.Kernel}");
        // Console.WriteLine($"Architecture: {os.Architecture}");
        //
        // // 2. Kiểm tra package manager
        // var managers = PackageManager.Detect();
        //
        // Console.WriteLine( "Package managers: " + string.Join(", ", managers));
        //
        // // 3. Nhập ứng dụng
        // string app = "code";
        //
        // // 4. Tìm phương thức cài đặt
        // var methods = ApplicationScanner.FindInstallationMethods(app);
        //
        // Console.WriteLine("Installation methods: " + string.Join(", ", methods));
        //
        // // 5. Quét dữ liệu
        // var files = ApplicationScanner.FindUserFiles(app);
        //
        // Console.WriteLine("User files: " + string.Join(", ", files));
        
        // // 6. Dry run
        // foreach (var method in methods)
        // {
        //     ApplicationRemover.Remove(app, method, true);
        // }
        //
        // 7. Kiểm tra dấu vết
        // var remaining = SystemCleaner.FindRemainingFiles(app);
        
        // Console.WriteLine(
        //     "Remaining files: " + string.Join(", ", remaining));

        // if (!SystemInfo.RequestRootPermission())
        // {
        //     Console.WriteLine("Không thể xác thực quyền root!");
        //     return;
        // }
        //
        // var result = SystemInfo.Run("id", "-u");
        // Console.WriteLine($"UID: {result}");
        //
        // var sudoResult = SystemInfo.Run("sudo", "-n", "id", "-u");
        // Console.WriteLine($"Sudo UID: {sudoResult}");
        //
        // var allRemaining = SystemCleaner.FindAllFiles("code");
        //
        // foreach (var file in allRemaining)
        // {
        //     Console.WriteLine(file);
        // }

        // var apps = await ApplicationScanner.GetInstalledApplications();
        //
        // foreach (var app in apps)
        // {
        //     Console.WriteLine($"{app.Name} - {app.Version} {app.PackageName} - {app.PackageManager}");
        // }
    }
}