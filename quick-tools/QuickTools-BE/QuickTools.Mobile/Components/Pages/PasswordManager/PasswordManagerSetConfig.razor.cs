using Microsoft.AspNetCore.Components;
using QuickTools.Core.Models;
using QuickTools.Mobile.Constants;
using QuickTools.Mobile.Services.Interfaces;

namespace QuickTools.Mobile.Components.Pages.PasswordManager
{
    public partial class PasswordManagerSetConfig : ComponentBase
    {
        [Inject] protected ISecureStorageService SecureStorageService { get; set; } = default!;

        [Parameter]
        public string? ExistingKey { get; set; }

        [Parameter]
        public string? CurrentUrl { get; set; }

        [Parameter]
        public string? CurrentApiKey { get; set; }

        [Parameter]
        public EventCallback<bool> VisibleChange { get; set; }

        [Parameter]
        public EventCallback<GoogleSheetConfig> ConfigSaved { get; set; }

        private string _oldKey = string.Empty;
        private string _newKey = string.Empty;
        private string _confirmNewKey = string.Empty;
        private string _url = string.Empty;
        private string _apiKey = string.Empty;

        private bool _oldKeyTouched;
        private bool _newKeyTouched;
        private bool _confirmNewKeyTouched;
        private bool _urlTouched;
        private bool _apiKeyTouched;

        private bool _showOldKey;
        private bool _showNewKey;
        private bool _showConfirmNewKey;
        private bool _showApiKey;
        private bool _isSaving;

        protected override void OnInitialized()
        {
            _url = CurrentUrl ?? string.Empty;
            _apiKey = CurrentApiKey ?? string.Empty;
        }

        /* ========================= validation ========================= */

        private string? OldKeyError
        {
            get
            {
                if (string.IsNullOrWhiteSpace(ExistingKey) || !_oldKeyTouched)
                {
                    return null;
                }

                if (string.IsNullOrWhiteSpace(_oldKey))
                {
                    return "Old key is required.";
                }

                return _oldKey == ExistingKey
                    ? null
                    : "Old key does not match.";
            }
        }

        private string? NewKeyError =>
            !_newKeyTouched
                ? null
                : string.IsNullOrWhiteSpace(_newKey)
                    ? "New key is required."
                    : null;

        private string? ConfirmNewKeyError
        {
            get
            {
                if (!_confirmNewKeyTouched)
                {
                    return null;
                }

                if (string.IsNullOrWhiteSpace(_confirmNewKey))
                {
                    return "Please confirm the new key.";
                }

                return _confirmNewKey == _newKey
                    ? null
                    : "New keys do not match.";
            }
        }

        private string? UrlError =>
            !_urlTouched
                ? null
                : string.IsNullOrWhiteSpace(_url)
                    ? "URL is required."
                    : null;

        private string? ApiKeyError =>
            !_apiKeyTouched
                ? null
                : string.IsNullOrWhiteSpace(_apiKey)
                    ? "API key is required."
                    : null;

        private bool HasErrors =>
            OldKeyError is not null ||
            NewKeyError is not null ||
            ConfirmNewKeyError is not null ||
            UrlError is not null ||
            ApiKeyError is not null;

        /* ========================= actions ========================= */

        private void ToggleOldKeyVisibility()
        {
            _showOldKey = !_showOldKey;
        }

        private void ToggleNewKeyVisibility()
        {
            SetNewKeyVisibility(!_showNewKey);
        }

        private void ToggleConfirmNewKeyVisibility()
        {
            SetNewKeyVisibility(!_showConfirmNewKey);
        }

        private void SetNewKeyVisibility(bool visible)
        {
            _showNewKey = visible;
            _showConfirmNewKey = visible;
        }

        private void ToggleApiKeyVisibility()
        {
            _showApiKey = !_showApiKey;
        }

        private async Task Close()
        {
            await VisibleChange.InvokeAsync(false);
        }

        private async Task OnSubmit()
        {
            MarkAllTouched();

            if (HasErrors)
            {
                return;
            }

            _isSaving = true;

            try
            {
                var googleSheetConfig =
                    await SecureStorageService.LoadOrDefaultAsync<GoogleSheetConfig>(AppConstants.GoogleSheetConfigKey);
                googleSheetConfig.Key = _newKey;
                googleSheetConfig.Url = _url.Trim();
                googleSheetConfig.ApiKey = _apiKey.Trim();
                await SecureStorageService.SaveAsync(AppConstants.GoogleSheetConfigKey, googleSheetConfig);
                await ConfigSaved.InvokeAsync(googleSheetConfig);

                // Đóng popup ngay khi lưu thành công
                await VisibleChange.InvokeAsync(false);
            }
            finally
            {
                _isSaving = false;
            }
        }

        private void MarkAllTouched()
        {
            _oldKeyTouched = true;
            _newKeyTouched = true;
            _confirmNewKeyTouched = true;
            _urlTouched = true;
            _apiKeyTouched = true;
        }
    }
}
