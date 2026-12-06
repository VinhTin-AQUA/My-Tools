using System.Text.Json.Serialization.Metadata;
using WebUISharp;

namespace LinuxUninstaller.Core
{
    public static class WebUIHandler
    {
        public static T? ReadRequest<T>(
            UIntPtr window,
            UIntPtr eventNumber,
            JsonTypeInfo<T> typeInfo)
            where T : class
        {
            var dataPtr = WebUI.InterfaceGetStringAt(
                window,
                eventNumber,
                UIntPtr.Zero);

            var jsonData = WebUI.PtrToString(dataPtr);

            return JsonHelper.Deserialize(jsonData, typeInfo);
        }

        public static WebUIResponse<T> CreateResponse<T>(
            string action,
            T? data,
            bool success = true,
            string description = "")
        {
            return new WebUIResponse<T>
            {
                Action = action,
                Title = action,
                Description = description,
                Success = success,
                Data = data
            };
        }

        public static WebUIResponse<T> CreateErrorResponse<T>(
            string action,
            string description)
        {
            return CreateResponse<T>(
                action,
                default,
                false,
                description);
        }
    }
}
