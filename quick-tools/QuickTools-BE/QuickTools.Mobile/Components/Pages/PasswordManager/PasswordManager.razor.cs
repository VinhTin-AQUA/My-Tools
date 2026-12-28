using System.Globalization;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using QuickTools.Core.Models;
using QuickTools.Mobile.Constants;
using QuickTools.Mobile.Services.Implementations;
using QuickTools.Mobile.Services.Interfaces;
using QuickTools.Services.PasswordManager;
using QuickTools.Shared.Helpers;

namespace QuickTools.Mobile.Components.Pages.PasswordManager
{
    public partial class PasswordManager : ComponentBase
    {
        [Inject]
        protected NavigationManager Navigation { get; set; } = default!;
        
        [Inject] protected NotificationService NotificationService { get; set; } = default!;
        [Inject] protected ISecureStorageService SecureStorageService { get; set; } = default!;
        
        public List<GoogleSheetPasswordModel> _passwords = [];

        private GoogleSheetPasswordModel? _selectedPassword;

        private bool _isLoading;
        private bool _isBackingUp;

        private string? _key;
        private string _url = string.Empty;
        private string _apiKey = string.Empty;

        private bool _showSetConfig;
        private bool _showViewPassword;
        private bool _showEditPassword;
        private bool _showDeletePassword;
        private bool _showAddPassword;

        private bool _showHeaderMenu;
        private bool _showItemMenu;

        private double _headerMenuX;
        private double _headerMenuY;
        private double _itemMenuX;
        private double _itemMenuY;
        
        protected override async Task OnInitializedAsync()
        {
            await OnReload();
        }

        private async Task LoadPasswords()
        {
            var googleSheetConfig =
                await SecureStorageService.LoadOrDefaultAsync<GoogleSheetConfig>(AppConstants.GoogleSheetConfigKey);
            
                        
            if (googleSheetConfig == null)
            {
                await NotificationService.ShowAsync(1, "Google Sheet Config is empty.", $"Please set key, url or api key");
                return;
            }

            _key = string.IsNullOrWhiteSpace(googleSheetConfig.Key) ? null : googleSheetConfig.Key;
            _url = googleSheetConfig.Url;
            _apiKey = googleSheetConfig.ApiKey;

            if (string.IsNullOrEmpty(googleSheetConfig.Key) || string.IsNullOrEmpty(googleSheetConfig.Url))
            {
                await NotificationService.ShowAsync(1, "Google Sheet Config is empty.", $"Please set key, url or api key");
                return;
            }

            
            var passwords = await GoogleSheetPasswordManagerService.GetAllAsync(googleSheetConfig.Url, googleSheetConfig.ApiKey);
            try
            {
                passwords.ForEach(p =>
                {
                    p.AccountName = AES256Helper.Decrypt(googleSheetConfig.Key, p.AccountName.Trim());
                    p.UserName = AES256Helper.Decrypt(googleSheetConfig.Key, p.UserName.Trim());
                    p.Password = AES256Helper.Decrypt(googleSheetConfig.Key, p.Password);
                    p.Note = AES256Helper.Decrypt(googleSheetConfig.Key, p.Note);
                });
                _passwords = passwords;
            }
            catch
            {
                _passwords = passwords;
                await NotificationService.ShowAsync(1, "Key is not correct.", "");
            }
        }

        /* ========================= navigation ========================= */

        private void GoBack()
        {
            Console.WriteLine("[PasswordManager] Navigate back");
            Navigation.NavigateTo("/");
        }

        /* ========================= header actions ========================= */

        private async Task OnReload()
        {
            if (_isLoading)
            {
                return;
            }
            
            _isLoading = true;
            try
            {
                await LoadPasswords();
            }
            finally
            {
                _isLoading = false;
            }
        }

        private void OpenHeaderMenu(MouseEventArgs args)
        {
            _showItemMenu = false;
            _showHeaderMenu = true;
            _headerMenuX = args.ClientX;
            _headerMenuY = args.ClientY;
        }

        private void OnSetConfig()
        {
            CloseMenus();
            Console.WriteLine("[PasswordManager] Open set config dialog");
            _showSetConfig = true;
        }

        private async Task OnBackup()
        {
            CloseMenus();

            if (_isBackingUp)
            {
                return;
            }
            _isBackingUp = true;

            try
            {
                var googleSheetConfig =
                    await SecureStorageService.LoadOrDefaultAsync<GoogleSheetConfig>(AppConstants.GoogleSheetConfigKey);

                if (googleSheetConfig == null || string.IsNullOrEmpty(googleSheetConfig.Key) || string.IsNullOrEmpty(googleSheetConfig.Url))
                {
                    throw new Exception("Google Sheet Config is empty.");
                }

                var r = await GoogleSheetPasswordManagerService.DuplicateFirstSheet(googleSheetConfig.Url, googleSheetConfig.ApiKey);
                if (r.Success)
                {
                    await NotificationService.ShowAsync(1, "Backup successfully", "");
                }
                else
                {
                    await NotificationService.ShowAsync(1, "Backup password failed", "");
                }
            }
            catch (Exception ex)
            {
                await NotificationService.ShowAsync(1, "Backup password failed", ex.Message);
            }
            finally
            {
                _isBackingUp = false;
            }
        }

        /* ========================= item actions ========================= */

        private void OpenItemMenu(MouseEventArgs args, GoogleSheetPasswordModel password)
        {
            _selectedPassword = password;
            _showHeaderMenu = false;
            _showItemMenu = true;
            _itemMenuX = args.ClientX;
            _itemMenuY = args.ClientY;
        }

        private void OnViewPassword()
        {
            if (_selectedPassword is null)
            {
                return;
            }

            CloseMenus();
            Console.WriteLine($"[PasswordManager] View password '{_selectedPassword.AccountName}'");
            _showViewPassword = true;
        }

        private void OnEditPassword()
        {
            if (_selectedPassword is null)
            {
                return;
            }

            CloseMenus();
            Console.WriteLine($"[PasswordManager] Edit password '{_selectedPassword.AccountName}'");
            _showEditPassword = true;
        }

        private void OnDeletePassword()
        {
            if (_selectedPassword is null)
            {
                return;
            }

            CloseMenus();
            Console.WriteLine($"[PasswordManager] Delete password '{_selectedPassword.AccountName}'");
            _showDeletePassword = true;
        }

        private void OpenAddPassword()
        {
            CloseMenus();
            Console.WriteLine("[PasswordManager] Open add password dialog");
            _showAddPassword = true;
        }

        private void CloseMenus()
        {
            _showHeaderMenu = false;
            _showItemMenu = false;
        }

        private static string MenuStyle(double x, double y)
        {
            return string.Create(
                CultureInfo.InvariantCulture,
                $"--pm-menu-x: {x}px; --pm-menu-y: {y}px;");
        }

        /* ========================= popup visibility ========================= */

        private void OnSetConfigVisibleChange(bool visible) => _showSetConfig = visible;

        private void OnViewPasswordVisibleChange(bool visible) => _showViewPassword = visible;

        private void OnEditPasswordVisibleChange(bool visible) => _showEditPassword = visible;

        private void OnDeletePasswordVisibleChange(bool visible) => _showDeletePassword = visible;

        private async Task OnAddPasswordVisibleChange(bool visible)
        {
            _showAddPassword = visible;
            await InvokeAsync(StateHasChanged);
        }

        /* ========================= popup results ========================= */

        private void OnConfigSaved(GoogleSheetConfig config)
        {
            _key = string.IsNullOrWhiteSpace(config.Key) ? null : config.Key;
            _url = config.Url;
            _apiKey = config.ApiKey;
            Console.WriteLine("[PasswordManager] Config saved");
        }

        private void OnPasswordAdded(GoogleSheetPasswordModel password)
        {
            var nextId = _passwords.Count == 0
                ? 1
                : _passwords.Max(item => item.Id) + 1;

            password.Id = nextId;
            _passwords.Add(password);
            Console.WriteLine($"[PasswordManager] Added '{password.AccountName}' (id: {password.Id})");
        }

        private void OnPasswordUpdated(GoogleSheetPasswordModel password)
        {
            var index = _passwords.FindIndex(item => item.Id == password.Id);
            if (index >= 0)
            {
                _passwords[index] = password;
            }

            if (_selectedPassword?.Id == password.Id)
            {
                _selectedPassword = password;
            }
            Console.WriteLine($"[PasswordManager] Updated '{password.AccountName}' (id: {password.Id})");
        }

        private void OnPasswordDeleted(int id)
        {
            _passwords.RemoveAll(item => item.Id == id);
            if (_selectedPassword?.Id == id)
            {
                _selectedPassword = null;
            }
            Console.WriteLine($"[PasswordManager] Deleted password (id: {id})");
        }
    }
}
