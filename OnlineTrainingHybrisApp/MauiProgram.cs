using Microsoft.Extensions.Logging;
using OnlineTrainingHybrisApp.Services;
using OnlineTrainingHybrisApp.Shared.Services;

namespace OnlineTrainingHybrisApp
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>();
                // ... (konfigurasi font)

            // Add device-specific services...
            builder.Services.AddSingleton<IFormFactor, FormFactor>();

            builder.Services.AddScoped(sp =>
                new HttpClient { BaseAddress = new Uri("http://localhost:5120/") });
            // **END: TAMBAHAN UNTUK KONEKSI API BACKEND**

            builder.Services.AddMauiBlazorWebView();
            // ... (DEBUG code)

            return builder.Build();
        }
    }
}