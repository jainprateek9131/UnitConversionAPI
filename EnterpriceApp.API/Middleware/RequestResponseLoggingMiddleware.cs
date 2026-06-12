using System.Text;

namespace EnterpriceApp.API.Middleware
{
    public class RequestResponseLoggingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<RequestResponseLoggingMiddleware> _logger;

        public RequestResponseLoggingMiddleware(
            RequestDelegate next,
            ILogger<RequestResponseLoggingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task Invoke(HttpContext context)
        {
            context.Request.EnableBuffering();

            string requestBody = string.Empty;

            using (var reader = new StreamReader(
                context.Request.Body,
                Encoding.UTF8,
                leaveOpen: true))
            {
                requestBody = await reader.ReadToEndAsync();
                context.Request.Body.Position = 0;
            }

            var originalResponseBody = context.Response.Body;

            using var responseBody = new MemoryStream();
            context.Response.Body = responseBody;

            await _next(context);

            responseBody.Position = 0;

            string responseText = await new StreamReader(responseBody)
                .ReadToEndAsync();

            responseBody.Position = 0;

            await responseBody.CopyToAsync(originalResponseBody);

            requestBody = requestBody
                .Replace("\r", "")
                .Replace("\n", "");

            responseText = responseText
                .Replace("\r", "")
                .Replace("\n", "");

            _logger.LogInformation(
                "{Method} {Url} | {StatusCode} | Req: {Request} | Res: {Response}",
                context.Request.Method,
                context.Request.Path,
                context.Response.StatusCode,
                requestBody,
                responseText);
        }
    }
}