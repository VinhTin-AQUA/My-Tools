using System.Text.Json.Serialization.Metadata;
using QuickTools.Core.Responses;
using WebUISharp;

namespace QuickTools.Windows.Handlers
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
    
    public static class WebUIBinding
    {
        /// <summary>
        ///     Bind một hàm async và gửi DUY NHẤT một response về client.
        ///     Không dùng WebUIBinder.BindAsyncFunction/BindAsyncFunctionWithNullValue vì sau khi
        ///     handler trả về, wrapper serialize kết quả thêm một lần bằng reflection-based
        ///     System.Text.Json (đã bị tắt do PublishAot=true) rồi ghi "Error: ..." vào event,
        ///     đè lên response thật. Ngoài ra wrapper còn truyền bind_id thay vì event_number.
        /// </summary>
        public static void BindAsyncFunction<TResponse>(
            UIntPtr window,
            string functionName,
            Func<UIntPtr, UIntPtr, IntPtr, UIntPtr, UIntPtr, Task<WebUIResponse<TResponse>>> handler,
            JsonTypeInfo<WebUIResponse<TResponse>> typeInfo)
        {
            WebUIBinder.Bind(window, functionName,
                (w, eventType, element, eventNumber, bindId) =>
                {
                    _ = Task.Run(async () =>
                    {
                        WebUIResponse<TResponse> response;
                        try
                        {
                            response = await handler(w, eventType, element, eventNumber, bindId);
                        }
                        catch (Exception ex)
                        {
                            Console.Error.WriteLine($"[{functionName}] {ex}");

                            response = new WebUIResponse<TResponse>
                            {
                                Action = functionName,
                                Title = functionName,
                                Success = false,
                                Description = ex.Message
                            };
                        }

                        WebUI.InterfaceSetResponse(
                            w,
                            eventNumber,
                            JsonHelper.Serialize(response, typeInfo));
                    });
                });
        }
    }

}