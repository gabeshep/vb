using MauiRestaurantMap.Views;

namespace MauiRestaurantMap;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();

        Routing.RegisterRoute(nameof(RestaurantDetailPage), typeof(RestaurantDetailPage));
    }
}
