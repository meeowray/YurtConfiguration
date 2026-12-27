using Microsoft.Extensions.Logging;

namespace YurtConfiguration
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
            builder.Services.AddTransient<ViewModels.ConstructorViewModel>();
            builder.Services.AddTransient<Views.ConstructorPage>();
            builder.Services.AddSingleton<Services.DatabaseService>();
            builder.Services.AddTransient<ViewModels.CartViewModel>();
            builder.Services.AddTransient<Views.CartPage>();
            builder.Services.AddTransient<ViewModels.OrderDetailsViewModel>();
            builder.Services.AddTransient<Views.OrderDetailsPage>();
            return builder.Build();
        }
    }
}
