namespace BookingSystem
{
    using BookingSystem.Security;
    using BookingSystem.Services.Booking;
    using BookingSystem.Services.Search;
    using Microsoft.AspNetCore.Builder;
    using Microsoft.AspNetCore.Diagnostics;
    using Microsoft.Extensions.DependencyInjection;
    using Microsoft.Extensions.Hosting;

    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            var app = BuildApplication(builder);

            RunApplication(app);
        }

        private static WebApplication BuildApplication(WebApplicationBuilder builder)
        {
            builder.Services.AddControllers();

            builder.Services.AddHttpClient("tripx", client =>
            {
                client.BaseAddress = new Uri("https://tripx-test-functions.azurewebsites.net/");
                client.Timeout = TimeSpan.FromSeconds(30);
            });

            builder.Services.AddSingleton<Repositories.IInMemoryStore, Repositories.InMemoryStore>();
            builder.Services.AddScoped<ISearchService, SearchService>();
            builder.Services.AddScoped<IBookingService, BookingService>();

            return builder.Build();
        }

        private static void RunApplication(WebApplication app)
        {
            app.UseExceptionHandler(errorApp =>
            {
                errorApp.Run(async context =>
                {
                    context.Response.StatusCode = StatusCodes.Status500InternalServerError;
                    context.Response.ContentType = "application/json";

                    var exceptionFeature = context.Features.Get<IExceptionHandlerFeature>();
                    var exception = exceptionFeature?.Error;

                    var logger = context.RequestServices.GetRequiredService<ILogger<Program>>();
                    logger.LogError(exception, "Unhandled exception");

                    await context.Response.WriteAsJsonAsync(new
                    {
                        error = "An unexpected error occurred. Please try again later.",
                        statusCode = context.Response.StatusCode
                    });
                });
            });

            app.UseHttpsRedirection();

            app.UseMiddleware<ApiKeyMiddleware>();

            app.MapControllers();

            app.Run();
        }
    }
}