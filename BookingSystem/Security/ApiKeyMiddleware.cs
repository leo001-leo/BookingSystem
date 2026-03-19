namespace BookingSystem.Security
{
    public sealed class ApiKeyMiddleware(RequestDelegate next, IConfiguration configuration)
    {
        private readonly RequestDelegate _next = next;
        private readonly IConfiguration _configuration = configuration;

        public async Task InvokeAsync(HttpContext context)
        {
            const string headerName = "X-Api-Key";
            string? expectedApiKey = _configuration["Authorization:ApiKey"];

            if (!context.Request.Headers.TryGetValue(headerName, out var providedApiKey))
            {
                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                context.Response.ContentType = "application/json";

                await context.Response.WriteAsJsonAsync(new
                {
                    error = "Missing authorization header",
                    statusCode = context.Response.StatusCode
                });
                return;
            }

            if (string.IsNullOrWhiteSpace(expectedApiKey) || providedApiKey != expectedApiKey)
            {
                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                context.Response.ContentType = "application/json";

                await context.Response.WriteAsJsonAsync(new
                {
                    error = "Invalid authorization header",
                    statusCode = context.Response.StatusCode
                });
                return;
            }

            await _next(context);
        }
    }
}
