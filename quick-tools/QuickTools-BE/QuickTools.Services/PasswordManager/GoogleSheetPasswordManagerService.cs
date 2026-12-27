using System.Net.Http.Json;
using System.Text.Json;
using QuickTools.Core.Models;

namespace QuickTools.Services.PasswordManager
{
    public class GoogleSheetPasswordManagerService
    {
        private static readonly HttpClient _httpClient;

        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            PropertyNameCaseInsensitive = true
        };

        static GoogleSheetPasswordManagerService()
        {
            // _apiUrl = apiUrl.TrimEnd('/');
            _httpClient = new HttpClient();
        }

        // Get all
        public static async Task<List<GoogleSheetPasswordModel>> GetAllAsync(string apiUrl, string apiKey)
        {
            var url = $"{apiUrl}?action=getAll&key={apiKey}";
            var response = await _httpClient.GetFromJsonAsync<List<GoogleSheetPasswordModel>>(
                url, JsonOptions);

            return response ?? new List<GoogleSheetPasswordModel>();
        }

        // CREATE: Thêm tài khoản
        public static async Task<GoogleSheetApiResult> CreateAsync(string apiUrl, string apiKey, GoogleSheetPasswordModel account)
        {
            var request = new GoogleSheetApiRequest<GoogleSheetPasswordModel>
            {
                Action = "create",
                Data = account
            };

            return await PostAsync(apiUrl, apiKey, request);
        }

        // UPDATE: Cập nhật tài khoản
        public static async Task<GoogleSheetApiResult> UpdateAsync(string apiUrl, string apiKey, int id, GoogleSheetPasswordModel account)
        {
            var request = new GoogleSheetApiRequest<GoogleSheetPasswordModel>
            {
                Action = "update",
                Data = account
            };

            return await PostAsync(apiUrl, apiKey, request);
        }

        // DELETE: Xóa tài khoản
        public static async Task<GoogleSheetApiResult> RemoveAsync(string apiUrl, string apiKey, int id)
        {
            var request = new GoogleSheetApiRequest<GoogleSheetPasswordModel>
            {
                Action = "remove",
                Data = new()
                {
                    Id = id
                }
            };

            return await PostAsync(apiUrl, apiKey, request);
        }
        
        // DUPLICATE first Sheet
        public static async Task<GoogleSheetApiResult> DuplicateFirstSheet(string apiUrl, string apiKey)
        {
            var request = new GoogleSheetApiRequest<GoogleSheetPasswordModel>
            {
                Action = "duplicateFirstSheet",
            };

            return await PostAsync(apiUrl, apiKey, request);
        }

        private static async Task<GoogleSheetApiResult> PostAsync<T>(
            string apiUrl,
            string apiKey,
            GoogleSheetApiRequest<T> request)
        {
            var payload = new
            {
                apiKey = apiKey,
                action = request.Action,
                data = request.Data
            };

            var response = await _httpClient.PostAsJsonAsync(
                apiUrl,
                payload,
                JsonOptions);

            response.EnsureSuccessStatusCode();

            var result = await response.Content
                .ReadFromJsonAsync<GoogleSheetApiResult>(JsonOptions);

            if (result == null)
                throw new InvalidOperationException(
                    "API không trả về kết quả hợp lệ.");

            if (!result.Success)
                throw new InvalidOperationException(
                    result.Message ?? "Thao tác thất bại.");

            return result;
        }
    }
}