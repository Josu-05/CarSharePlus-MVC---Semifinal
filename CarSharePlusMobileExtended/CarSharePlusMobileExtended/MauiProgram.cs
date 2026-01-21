using Microsoft.Extensions.Logging;
using CommunityToolkit.Maui;
using SkiaSharp.Views.Maui.Controls.Hosting; // Importante para gráficas
using CarSharePlusMobileExtended.Pages;
using CarSharePlusShared.Services;
using CarSharePlusShared.ViewModels;
using CarSharePlusMobileExtended.ViewModels;
using System.Net;

namespace CarSharePlusMobileExtended
{
    public static class MauiProgram
    {
        const string BaseUrl = "https://b2l2fv2j-7080.brs.devtunnels.ms/";

        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();

            builder
                .UseMauiApp<App>()
                .UseMauiCommunityToolkit()
                .UseSkiaSharp()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

#if ANDROID || IOS
            builder.UseMauiMaps();
#endif

#if DEBUG
            builder.Logging.AddDebug();
#endif

            // 1. CONFIGURACIÓN HTTP
            builder.Services.AddSingleton(sp =>
            {
                var handler = new HttpClientHandler
                {
                    UseCookies = true,
                    CookieContainer = new CookieContainer()
                };
                return new HttpClient(handler);
            });

            // 2. SERVICIOS
            builder.Services.AddSingleton<IReservaService>(sp => new ReservaService(sp.GetRequiredService<HttpClient>(), BaseUrl));
            builder.Services.AddSingleton(sp => new DashboardService(sp.GetRequiredService<HttpClient>(), BaseUrl));
            builder.Services.AddSingleton(sp => new EvaluacionService(sp.GetRequiredService<HttpClient>(), BaseUrl));
            builder.Services.AddSingleton(sp => new UsuarioService(sp.GetRequiredService<HttpClient>(), BaseUrl));

            // 3. VIEWMODELS (solo los que usas)
            builder.Services.AddTransient<LoginViewModel>();
            builder.Services.AddTransient<DashboardViewModel>();
            builder.Services.AddTransient<EvaluacionesViewModel>();
            builder.Services.AddTransient<PerfilViewModel>();
            builder.Services.AddTransient<RecomendacionesViewModel>();
            builder.Services.AddTransient<AgregarEvaluacionViewModel>();

            // ... (servicios y viewmodels igual que antes)

            // 4. PAGES
            builder.Services.AddTransient<LoginPage>();
            builder.Services.AddTransient<DashboardPage>();
            builder.Services.AddTransient<EvaluacionesPage>();
            builder.Services.AddTransient<PerfilPage>();
            builder.Services.AddTransient<RecomendacionesPage>();
            builder.Services.AddTransient<MainPage>();
            builder.Services.AddTransient<AgregarEvaluacionPage>();

            // IMPORTANTE: App y AppShell suelen ser Singletons o manejados por el framework
            builder.Services.AddSingleton<AppShell>();

            return builder.Build(); // No llames a UseMauiApp aquí abajo otra vez.
        }
    }
}
