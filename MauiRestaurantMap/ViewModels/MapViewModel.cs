using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MauiRestaurantMap.Models;
using MauiRestaurantMap.Services;
using MauiRestaurantMap.Views;

namespace MauiRestaurantMap.ViewModels;

public partial class MapViewModel : ObservableObject
{
    private readonly RestaurantService _restaurantService;

    [ObservableProperty]
    private ObservableCollection<Restaurant> _restaurants = new();

    public MapViewModel(RestaurantService restaurantService)
    {
        _restaurantService = restaurantService;
        LoadRestaurants();
    }

    private void LoadRestaurants()
    {
        var restaurants = _restaurantService.GetAllRestaurants();
        Restaurants = new ObservableCollection<Restaurant>(restaurants);
    }

    [RelayCommand]
    private async Task NavigateToDetail(Restaurant restaurant)
    {
        if (restaurant is null)
            return;

        await Shell.Current.GoToAsync(nameof(RestaurantDetailPage), new Dictionary<string, object>
        {
            { "Restaurant", restaurant }
        });
    }
}
