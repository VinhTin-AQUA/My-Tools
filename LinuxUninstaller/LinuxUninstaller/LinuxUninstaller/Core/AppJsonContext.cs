using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;
using LinuxUninstaller.DTOs.ApplicationDtos;
using LinuxUninstaller.Models;

namespace LinuxUninstaller.Core
{
    [JsonSourceGenerationOptions(
        PropertyNameCaseInsensitive = true,
        PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase,
        WriteIndented = true)]
    [JsonSerializable(typeof(ApplicationRequestDto))]
    [JsonSerializable(typeof(ApplicationInfo))]
    [JsonSerializable(typeof(List<ApplicationInfo>))]
    [JsonSerializable(typeof(WebUIResponse<ApplicationInfo>))]
    [JsonSerializable(typeof(WebUIResponse<List<ApplicationInfo>>))]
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