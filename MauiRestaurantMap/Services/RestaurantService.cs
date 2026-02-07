using MauiRestaurantMap.Models;

namespace MauiRestaurantMap.Services;

public class RestaurantService
{
    private readonly List<Restaurant> _restaurants;

    public RestaurantService()
    {
        _restaurants = GenerateSeedData();
    }

    public List<Restaurant> GetAllRestaurants() => _restaurants;

    public Restaurant? GetRestaurantById(int id) => _restaurants.FirstOrDefault(r => r.Id == id);

    private static List<Restaurant> GenerateSeedData()
    {
        return new List<Restaurant>
        {
            new()
            {
                Id = 1,
                Name = "Mama's Fish House",
                Description = "Iconic oceanfront restaurant serving fresh-caught fish prepared with Hawaiian and Polynesian flavors. A Maui institution since 1973, locally owned by the Christenson family.",
                Cuisine = "Hawaiian Seafood",
                Address = "799 Poho Pl, Paia, HI 96779",
                Phone = "(808) 579-8488",
                Website = "https://www.mamasfishhouse.com",
                MenuUrl = "https://www.mamasfishhouse.com/dinner-menu/",
                Latitude = 20.9375,
                Longitude = -156.3353,
                PriceRange = "$$$$",
                Hours = "Daily 11:00 AM – 9:00 PM",
                FoodImages = new List<FoodImage>
                {
                    new() { Url = "https://images.unsplash.com/photo-1579783902614-a3fb3927b6a5?w=800", Caption = "Fresh Catch of the Day" },
                    new() { Url = "https://images.unsplash.com/photo-1534604973900-c43ab4c2e0ab?w=800", Caption = "Macadamia Nut Crusted Mahi Mahi" },
                    new() { Url = "https://images.unsplash.com/photo-1559339352-11d035aa65de?w=800", Caption = "Polynesian Black Pearl Dessert" }
                }
            },
            new()
            {
                Id = 2,
                Name = "Tin Roof Maui",
                Description = "Chef Sheldon Simeon's casual takeout spot serving local-style plate lunches with creative twists. Born and raised in Hilo, Sheldon brings authentic Hawaiian flavors.",
                Cuisine = "Local Hawaiian Plate Lunch",
                Address = "360 Papa Pl #6, Kahului, HI 96732",
                Phone = "(808) 868-0753",
                Website = "https://www.tinroofmaui.com",
                MenuUrl = "https://www.tinroofmaui.com/menu",
                Latitude = 20.8783,
                Longitude = -156.4566,
                PriceRange = "$",
                Hours = "Mon–Sat 10:00 AM – 2:00 PM",
                FoodImages = new List<FoodImage>
                {
                    new() { Url = "https://images.unsplash.com/photo-1546069901-ba9599a7e63c?w=800", Caption = "Garlic Noodles" },
                    new() { Url = "https://images.unsplash.com/photo-1512058564366-18510be2db19?w=800", Caption = "Mochiko Chicken Plate" },
                    new() { Url = "https://images.unsplash.com/photo-1567620905732-2d1ec7ab7445?w=800", Caption = "Pork Belly Bowl" }
                }
            },
            new()
            {
                Id = 3,
                Name = "Leoda's Kitchen and Pie Shop",
                Description = "Family-owned comfort food restaurant and bakery in Olowalu known for handmade pies and hearty sandwiches. A beloved stop on the road to Lahaina.",
                Cuisine = "American Comfort / Bakery",
                Address = "820 Olowalu Village Rd, Lahaina, HI 96761",
                Phone = "(808) 662-3600",
                Website = "https://www.leodas.com",
                MenuUrl = "https://www.leodas.com/menu",
                Latitude = 20.8106,
                Longitude = -156.6029,
                PriceRange = "$$",
                Hours = "Daily 7:00 AM – 8:00 PM",
                FoodImages = new List<FoodImage>
                {
                    new() { Url = "https://images.unsplash.com/photo-1535920527002-b35e96722eb9?w=800", Caption = "Famous Banana Cream Pie" },
                    new() { Url = "https://images.unsplash.com/photo-1509722747041-616f39b57569?w=800", Caption = "Savory Hand Pies" },
                    new() { Url = "https://images.unsplash.com/photo-1484723091739-30a097e8f929?w=800", Caption = "Hearty Club Sandwich" }
                }
            },
            new()
            {
                Id = 4,
                Name = "Hali'imaile General Store",
                Description = "Chef Bev Gannon's upcountry restaurant in a converted 1929 plantation store. A pioneer of Hawaiian Regional Cuisine, blending local ingredients with global techniques.",
                Cuisine = "Hawaiian Regional",
                Address = "900 Hali'imaile Rd, Makawao, HI 96768",
                Phone = "(808) 572-2666",
                Website = "https://www.hgsmaui.com",
                MenuUrl = "https://www.hgsmaui.com/menus/",
                Latitude = 20.8726,
                Longitude = -156.3406,
                PriceRange = "$$$",
                Hours = "Mon–Sat 11:00 AM – 9:00 PM",
                FoodImages = new List<FoodImage>
                {
                    new() { Url = "https://images.unsplash.com/photo-1504674900247-0877df9cc836?w=800", Caption = "Crab Pizza" },
                    new() { Url = "https://images.unsplash.com/photo-1555939594-58d7cb561ad1?w=800", Caption = "Asian Duck Tacos" },
                    new() { Url = "https://images.unsplash.com/photo-1565299624946-b28f40a0ae38?w=800", Caption = "Sashimi Napoleon" }
                }
            },
            new()
            {
                Id = 5,
                Name = "Sam Sato's",
                Description = "Family-run noodle house since 1933, famous for dry mein noodles and fresh-baked manju pastries. A Wailuku institution passed down through generations.",
                Cuisine = "Japanese-Hawaiian",
                Address = "1750 Wili Pa Loop, Wailuku, HI 96793",
                Phone = "(808) 244-7124",
                Website = "",
                MenuUrl = "",
                Latitude = 20.8918,
                Longitude = -156.5048,
                PriceRange = "$",
                Hours = "Mon–Sat 7:00 AM – 2:00 PM",
                FoodImages = new List<FoodImage>
                {
                    new() { Url = "https://images.unsplash.com/photo-1569718212165-3a8278d5f624?w=800", Caption = "Famous Dry Mein Noodles" },
                    new() { Url = "https://images.unsplash.com/photo-1563245372-f21724e3856d?w=800", Caption = "Fresh Manju Pastries" },
                    new() { Url = "https://images.unsplash.com/photo-1552611052-33e04de1b100?w=800", Caption = "Saimin Noodle Soup" }
                }
            },
            new()
            {
                Id = 6,
                Name = "Grandma's Coffee House",
                Description = "Family farm and café in upcountry Maui, growing and roasting their own coffee since 1918. Five generations of the Franco family have tended these Kula coffee fields.",
                Cuisine = "Café / Breakfast",
                Address = "9232 Kula Hwy, Kula, HI 96790",
                Phone = "(808) 878-2140",
                Website = "https://www.grandmascoffee.com",
                MenuUrl = "https://www.grandmascoffee.com/menu",
                Latitude = 20.7635,
                Longitude = -156.3248,
                PriceRange = "$",
                Hours = "Daily 7:00 AM – 5:00 PM",
                FoodImages = new List<FoodImage>
                {
                    new() { Url = "https://images.unsplash.com/photo-1495474472287-4d71bcdd2085?w=800", Caption = "Estate-Grown Kula Coffee" },
                    new() { Url = "https://images.unsplash.com/photo-1567620905732-2d1ec7ab7445?w=800", Caption = "Macadamia Nut Pancakes" },
                    new() { Url = "https://images.unsplash.com/photo-1484723091739-30a097e8f929?w=800", Caption = "Fresh Baked Pastries" }
                }
            },
            new()
            {
                Id = 7,
                Name = "Paia Fish Market",
                Description = "Locally owned seafood spot known for fresh fish tacos, burgers, and plates. Started in the surf town of Paia, serving the freshest catch from local fishermen.",
                Cuisine = "Seafood",
                Address = "100 Baldwin Ave, Paia, HI 96779",
                Phone = "(808) 579-8030",
                Website = "https://www.paiafishmarket.com",
                MenuUrl = "https://www.paiafishmarket.com/menu",
                Latitude = 20.9163,
                Longitude = -156.3697,
                PriceRange = "$$",
                Hours = "Daily 11:00 AM – 9:30 PM",
                FoodImages = new List<FoodImage>
                {
                    new() { Url = "https://images.unsplash.com/photo-1551504734-5ee1c4a1479b?w=800", Caption = "Fresh Fish Tacos" },
                    new() { Url = "https://images.unsplash.com/photo-1568901346375-23c9450c58cd?w=800", Caption = "Ahi Burger" },
                    new() { Url = "https://images.unsplash.com/photo-1534604973900-c43ab4c2e0ab?w=800", Caption = "Grilled Catch Plate" }
                }
            },
            new()
            {
                Id = 8,
                Name = "Ululani's Hawaiian Shave Ice",
                Description = "Award-winning shave ice founded by Ululani and David Yamashiro. Uses only real fruit syrups, locally sourced ingredients, and ultra-fine shaved ice.",
                Cuisine = "Shave Ice / Dessert",
                Address = "819 Front St, Lahaina, HI 96761",
                Phone = "(808) 877-3700",
                Website = "https://www.ululanishawaiianshaveice.com",
                MenuUrl = "https://www.ululanishawaiianshaveice.com/menu/",
                Latitude = 20.8711,
                Longitude = -156.6789,
                PriceRange = "$",
                Hours = "Daily 10:30 AM – 6:00 PM",
                FoodImages = new List<FoodImage>
                {
                    new() { Url = "https://images.unsplash.com/photo-1501443762994-82bd5dace89a?w=800", Caption = "Rainbow Shave Ice" },
                    new() { Url = "https://images.unsplash.com/photo-1563805042-7684c019e1cb?w=800", Caption = "Lilikoi Cream Shave Ice" },
                    new() { Url = "https://images.unsplash.com/photo-1497034825429-c343d7c6a68f?w=800", Caption = "No Ka Oi Combo" }
                }
            },
            new()
            {
                Id = 9,
                Name = "Nuka",
                Description = "Intimate sushi restaurant in Haiku run by Chef Elaine Rothermel. Serves creative Japanese cuisine with island-caught fish and locally grown produce.",
                Cuisine = "Japanese / Sushi",
                Address = "780 Haiku Rd, Haiku, HI 96708",
                Phone = "(808) 575-2939",
                Website = "",
                MenuUrl = "",
                Latitude = 20.9225,
                Longitude = -156.2892,
                PriceRange = "$$$",
                Hours = "Tue–Sat 4:30 PM – 9:00 PM",
                FoodImages = new List<FoodImage>
                {
                    new() { Url = "https://images.unsplash.com/photo-1579871494447-9811cf80d66c?w=800", Caption = "Omakase Sushi Selection" },
                    new() { Url = "https://images.unsplash.com/photo-1553621042-f6e147245754?w=800", Caption = "Fresh Nigiri Platter" },
                    new() { Url = "https://images.unsplash.com/photo-1617196034796-73dfa7b1fd56?w=800", Caption = "Specialty Roll" }
                }
            },
            new()
            {
                Id = 10,
                Name = "T. Komoda Store & Bakery",
                Description = "Family bakery in Makawao since 1916, famous for cream puffs and stick doughnuts. The Komoda family has served the upcountry community for over a century.",
                Cuisine = "Bakery",
                Address = "3674 Baldwin Ave, Makawao, HI 96768",
                Phone = "(808) 572-7261",
                Website = "",
                MenuUrl = "",
                Latitude = 20.9191,
                Longitude = -156.3330,
                PriceRange = "$",
                Hours = "Mon–Sat 7:00 AM – 2:00 PM",
                FoodImages = new List<FoodImage>
                {
                    new() { Url = "https://images.unsplash.com/photo-1558326567-98ae2405596b?w=800", Caption = "Famous Stick Doughnuts" },
                    new() { Url = "https://images.unsplash.com/photo-1486427944544-d2c246c4df14?w=800", Caption = "Cream Puffs" },
                    new() { Url = "https://images.unsplash.com/photo-1509440159596-0249088772ff?w=800", Caption = "Assorted Pastries" }
                }
            },
            new()
            {
                Id = 11,
                Name = "Kula Bistro",
                Description = "Charming upcountry bistro owned by Chef Luciano Zanon, offering farm-to-table Italian-inspired dishes made with ingredients from nearby Kula farms.",
                Cuisine = "Italian-Hawaiian Fusion",
                Address = "4566 Lower Kula Rd, Kula, HI 96790",
                Phone = "(808) 871-2960",
                Website = "https://www.kulabistro.com",
                MenuUrl = "https://www.kulabistro.com/menu",
                Latitude = 20.7910,
                Longitude = -156.3280,
                PriceRange = "$$",
                Hours = "Daily 7:30 AM – 8:30 PM",
                FoodImages = new List<FoodImage>
                {
                    new() { Url = "https://images.unsplash.com/photo-1565299624946-b28f40a0ae38?w=800", Caption = "Wood-Fired Pizza" },
                    new() { Url = "https://images.unsplash.com/photo-1473093295043-cdd812d0e601?w=800", Caption = "Farm Fresh Pasta" },
                    new() { Url = "https://images.unsplash.com/photo-1482049016688-2d3e1b311543?w=800", Caption = "Kula Strawberry Dessert" }
                }
            },
            new()
            {
                Id = 12,
                Name = "Da Kitchen",
                Description = "Local-style plate lunch restaurant serving generous portions of Hawaiian comfort food. Owned by a Maui family passionate about authentic island flavors.",
                Cuisine = "Hawaiian Plate Lunch",
                Address = "425 Koloa St #104, Kahului, HI 96732",
                Phone = "(808) 871-7782",
                Website = "https://www.da-kitchen.com",
                MenuUrl = "https://www.da-kitchen.com/menu",
                Latitude = 20.8805,
                Longitude = -156.4670,
                PriceRange = "$",
                Hours = "Mon–Sat 9:00 AM – 9:00 PM",
                FoodImages = new List<FoodImage>
                {
                    new() { Url = "https://images.unsplash.com/photo-1546069901-ba9599a7e63c?w=800", Caption = "Kalua Pork Plate" },
                    new() { Url = "https://images.unsplash.com/photo-1555939594-58d7cb561ad1?w=800", Caption = "Loco Moco" },
                    new() { Url = "https://images.unsplash.com/photo-1512058564366-18510be2db19?w=800", Caption = "Chicken Katsu" }
                }
            }
        };
    }
}
