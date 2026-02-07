using MauiRestaurantMap.ViewModels;

namespace MauiRestaurantMap.Views;

public partial class RestaurantDetailPage : ContentPage
{
    public RestaurantDetailPage(RestaurantDetailViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
