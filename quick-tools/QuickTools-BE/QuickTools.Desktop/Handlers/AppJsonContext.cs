using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;
using QuickTools.Core.Models;
using QuickTools.Core.Responses;

namespace QuickTools.Windows.Handlers
{
    [JsonSourceGenerationOptions(
        PropertyNameCaseInsensitive = true,
        PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase,
        WriteIndented = true)]
    
    [JsonSerializable(typeof(WebUIResponse<bool>))]
    [JsonSerializable(typeof(WebUIResponse<List<GoogleSheetPasswordModel>>))]
    internal partial class AppJsonContext : JsonSerializerContext
    {
    }

    public static class JsonHelper
    {
        public static T? Deserialize<T>(
            string json,
            JsonTypeInfo<T> typeInfo)
        {
            if (string.IsNullOrWhiteSpace(json))
                return default;

            return JsonSerializer.Deserialize(json, typeInfo);
        }

        public static string Serialize<T>(
            T data,
            JsonTypeInfo<T> typeInfo)
        {
            return JsonSerializer.Serialize(data, typeInfo);
        }
    }
}