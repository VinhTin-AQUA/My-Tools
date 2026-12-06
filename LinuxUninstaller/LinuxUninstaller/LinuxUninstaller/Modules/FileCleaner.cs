namespace LinuxUninstaller.Modules
{
    public static class FileCleaner
    {
        // Xóa một đường dẫn đã được xác minh
        public static bool DeletePath(string path, bool dryRun = true)
        {
            try
            {
                string fullPath = Path.GetFullPath(path);

                string home = Path.GetFullPath(
                    Environment.GetFolderPath(
                        Environment.SpecialFolder.UserProfile));

                string relative = Path.GetRelativePath(home, fullPath);

                if (relative == "." ||
                    relative == ".." ||
                    relative.StartsWith(
                        ".." + Path.DirectorySeparatorChar) ||
                    Path.IsPathRooted(relative))
                    return false;

                if (dryRun)
                {
                    Console.WriteLine($"[DRY RUN] Delete: {fullPath}");
                    return true;
                }

                if (Directory.Exists(fullPath))
                {
                    Directory.Delete(fullPath, true);
                    return true;
                }

                if (File.Exists(fullPath))
                {
                    File.Delete(fullPath);
                    return true;
                }

                return false;
            }
            catch
            {
                return false;
            }
        }

        // Xóa danh sách dữ liệu
        public static int DeleteFiles(List<string> paths, bool dryRun = true)
        {
            int count = 0;

            foreach (var path in paths)
            {
                if (DeletePath(path, dryRun))
                    count++;
            }

            return count;
        }

        // Dọn dữ liệu người dùng của ứng dụng
        public static int CleanUserData(
            string app,
            bool dryRun = true)
        {
            var files = ApplicationScanner.FindUserFiles(app);

            return DeleteFiles(files, dryRun);
        }
    }
}