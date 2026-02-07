# Maui Eats - Locally Owned Restaurant Map

A .NET MAUI mobile app that displays locally owned restaurants on the island of Maui, Hawaii on a Google Map. Tap a restaurant pin to view its profile with food photos, menu links, and contact info.

## Features

- **Interactive Google Map** centered on Maui with restaurant pins
- **Restaurant Profiles** with descriptions, hours, and contact details
- **Swipeable Image Carousel** showcasing food from each restaurant
- **View Menu** button that opens the restaurant's menu in a browser
- **Get Directions** integration with native maps
- **Call Restaurant** with one tap
- Horizontal scrollable restaurant list overlay on the map

## Restaurants Included

12 locally owned Maui restaurants across the island:

| Restaurant | Location | Cuisine |
|---|---|---|
| Mama's Fish House | Paia | Hawaiian Seafood |
| Tin Roof Maui | Kahului | Local Plate Lunch |
| Leoda's Kitchen & Pie Shop | Olowalu | Comfort / Bakery |
| Hali'imaile General Store | Makawao | Hawaiian Regional |
| Sam Sato's | Wailuku | Japanese-Hawaiian |
| Grandma's Coffee House | Kula | Cafe / Breakfast |
| Paia Fish Market | Paia | Seafood |
| Ululani's Hawaiian Shave Ice | Lahaina | Shave Ice |
| Nuka | Haiku | Japanese / Sushi |
| T. Komoda Store & Bakery | Makawao | Bakery |
| Kula Bistro | Kula | Italian-Hawaiian |
| Da Kitchen | Kahului | Hawaiian Plate Lunch |

## Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [Visual Studio 2022](https://visualstudio.microsoft.com/) with the .NET MAUI workload, **or** the `maui` workload via CLI:
  ```
  dotnet workload install maui
  ```
- A Google Maps API key (for Android)

## Setup

### 1. Clone the repository

```bash
git clone <repo-url>
cd vb
```

### 2. Add your Google Maps API key

**Android:** Edit `MauiRestaurantMap/Platforms/Android/AndroidManifest.xml` and replace:
```xml
android:value="YOUR_GOOGLE_MAPS_API_KEY"
```
with your actual Google Maps API key.

**iOS:** Google Maps on iOS via .NET MAUI uses Apple Maps by default. If you want Google Maps on iOS, you'll need the `Xamarin.GooglePlayServices.Maps` NuGet package and additional configuration.

### 3. Build and run

```bash
# Android
dotnet build -t:Run -f net8.0-android

# iOS (macOS only)
dotnet build -t:Run -f net8.0-ios
```

Or open `MauiRestaurantMap.sln` in Visual Studio and press F5.

## Project Structure

```
MauiRestaurantMap/
├── Models/
│   └── Restaurant.cs          # Restaurant and FoodImage data models
├── Services/
│   └── RestaurantService.cs   # Restaurant data (seed data for 12 restaurants)
├── ViewModels/
│   ├── MapViewModel.cs        # Map page logic and navigation
│   └── RestaurantDetailViewModel.cs  # Detail page logic, menu/directions
├── Views/
│   ├── MapPage.xaml/cs        # Google Map with pins and list overlay
│   └── RestaurantDetailPage.xaml/cs  # Restaurant profile with carousel
├── Platforms/
│   ├── Android/               # Android-specific config
│   └── iOS/                   # iOS-specific config
└── Resources/
    ├── Styles/                # Colors and global styles
    ├── AppIcon/               # App icon SVGs
    └── Splash/                # Splash screen SVG
```

## Architecture

- **MVVM Pattern** using CommunityToolkit.Mvvm for clean separation
- **Shell Navigation** for page routing with parameter passing
- **Dependency Injection** via MAUI's built-in DI container
- **Microsoft.Maui.Controls.Maps** for Google Maps integration

## Extending

To add more restaurants, edit `Services/RestaurantService.cs` and add entries to the seed data list. Each restaurant needs:
- Name, description, cuisine type
- GPS coordinates (latitude/longitude)
- Address, phone, website, menu URL
- Food image URLs with captions
