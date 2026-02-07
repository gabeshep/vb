namespace MauiRestaurantMap.Models;

public class Restaurant
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Cuisine { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Website { get; set; } = string.Empty;
    public string MenuUrl { get; set; } = string.Empty;
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public string PriceRange { get; set; } = string.Empty;
    public string Hours { get; set; } = string.Empty;
    public bool IsLocallyOwned { get; set; } = true;
    public List<FoodImage> FoodImages { get; set; } = new();
}

public class FoodImage
{
    public string Url { get; set; } = string.Empty;
    public string Caption { get; set; } = string.Empty;
}
