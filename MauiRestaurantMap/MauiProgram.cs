using Microsoft.Maui.Controls.Hosting;
using Microsoft.Maui.Hosting;
using MauiRestaurantMap.Services;
using MauiRestaurantMap.ViewModels;
using MauiRestaurantMap.Views;

namespace MauiRestaurantMap;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .UseMauiMaps()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

        // Services
        builder.Services.AddSingleton<RestaurantService>();

        // ViewModels
        builder.Services.AddSingleton<MapViewModel>();
        builder.Services.AddTransient<RestaurantDetailViewModel>();

        // Views
        builder.Services.AddSingleton<MapPage>();
        builder.Services.AddTransient<RestaurantDetailPage>();

        return builder.Build();
    }
}
