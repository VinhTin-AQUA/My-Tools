using System.Text.Json.Serialization.Metadata;
using WebUISharp;

namespace LinuxUninstaller.Core
{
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
