using Microsoft.Extensions.Logging;

namespace M_HIke
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

#if DEBUG
    		builder.Logging.AddDebug();
#endif

            // Register Services
            builder.Services.AddSingleton<Services.DatabaseService>();

            // Register Shell
            builder.Services.AddSingleton<AppShell>();

            // Register Pages
            builder.Services.AddSingleton<Views.HomePage>();
            builder.Services.AddTransient<Views.AddHikePage>();
            builder.Services.AddTransient<Views.EditHikePage>();

            return builder.Build();
        }
    }
}
