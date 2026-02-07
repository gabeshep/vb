using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MauiRestaurantMap.Models;

namespace MauiRestaurantMap.ViewModels;

[QueryProperty(nameof(Restaurant), "Restaurant")]
public partial class RestaurantDetailViewModel : ObservableObject
{
    [ObservableProperty]
    private Restaurant? _restaurant;

    [ObservableProperty]
    private ObservableCollection<FoodImage> _foodImages = new();

    [ObservableProperty]
    private int _currentImageIndex;

    [ObservableProperty]
    private string _currentImageCaption = string.Empty;

    partial void OnRestaurantChanged(Restaurant? value)
    {
        if (value is null)
            return;

        FoodImages = new ObservableCollection<FoodImage>(value.FoodImages);
        if (FoodImages.Count > 0)
        {
            CurrentImageIndex = 0;
            CurrentImageCaption = FoodImages[0].Caption;
        }
    }

    partial void OnCurrentImageIndexChanged(int value)
    {
        if (FoodImages.Count > 0 && value >= 0 && value < FoodImages.Count)
        {
            CurrentImageCaption = FoodImages[value].Caption;
        }
    }

    [RelayCommand]
    private async Task OpenMenu()
    {
        if (Restaurant is null || string.IsNullOrEmpty(Restaurant.MenuUrl))
        {
            await Shell.Current.DisplayAlert("Menu", "No menu link available for this restaurant.", "OK");
            return;
        }

        await Browser.Default.OpenAsync(Restaurant.MenuUrl, BrowserLaunchMode.SystemPreferred);
    }

    [RelayCommand]
    private async Task OpenWebsite()
    {
        if (Restaurant is null || string.IsNullOrEmpty(Restaurant.Website))
        {
            await Shell.Current.DisplayAlert("Website", "No website available for this restaurant.", "OK");
            return;
        }

        await Browser.Default.OpenAsync(Restaurant.Website, BrowserLaunchMode.SystemPreferred);
    }

    [RelayCommand]
    private async Task CallRestaurant()
    {
        if (Restaurant is null || string.IsNullOrEmpty(Restaurant.Phone))
            return;

        try
        {
            PhoneDialer.Default.Open(Restaurant.Phone);
        }
        catch (FeatureNotSupportedException)
        {
            await Shell.Current.DisplayAlert("Error", "Phone dialer is not supported on this device.", "OK");
        }
    }

    [RelayCommand]
    private async Task OpenDirections()
    {
        if (Restaurant is null)
            return;

        var location = new Location(Restaurant.Latitude, Restaurant.Longitude);
        var options = new MapLaunchOptions { Name = Restaurant.Name };

        try
        {
            await Map.Default.OpenAsync(location, options);
        }
        catch (Exception)
        {
            await Shell.Current.DisplayAlert("Error", "Could not open maps application.", "OK");
        }
    }
}
