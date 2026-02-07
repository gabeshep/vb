using Microsoft.Maui.Controls.Maps;
using Microsoft.Maui.Maps;
using MauiRestaurantMap.Models;
using MauiRestaurantMap.ViewModels;

namespace MauiRestaurantMap.Views;

public partial class MapPage : ContentPage
{
    private readonly MapViewModel _viewModel;

    public MapPage(MapViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
        _viewModel = viewModel;

        // Center map on Maui
        var mauiCenter = new Location(20.8783, -156.4500);
        var mapSpan = MapSpan.FromCenterAndRadius(mauiCenter, Distance.FromMiles(15));
        RestaurantMap.MoveToRegion(mapSpan);

        AddRestaurantPins();
    }

    private void AddRestaurantPins()
    {
        foreach (var restaurant in _viewModel.Restaurants)
        {
            var pin = new Pin
            {
                Label = restaurant.Name,
                Address = restaurant.Cuisine + " · " + restaurant.PriceRange,
                Type = PinType.Place,
                Location = new Location(restaurant.Latitude, restaurant.Longitude)
            };

            pin.InfoWindowClicked += async (s, e) =>
            {
                await _viewModel.NavigateToDetailCommand.ExecuteAsync(restaurant);
            };

            pin.MarkerClicked += (s, e) =>
            {
                // Show info window, don't navigate immediately
                e.HideInfoWindow = false;
            };

            RestaurantMap.Pins.Add(pin);
        }
    }
}
