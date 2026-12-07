using LiquorShop.Models;
using Microsoft.EntityFrameworkCore;

namespace LiquorShop.Data;

// This class fills the database with starter products
// so the shop is not empty when you first run it.
public static class DbInitializer
{
    // Seed() is called once when the app starts
    public static void Seed(ShopDbContext db)
    {
        // Create the database file (shop.db) if it doesn't exist yet
        db.Database.EnsureCreated();

        // If products already exist, don't add them again
        // This stops duplicates every time you restart the app
        if (db.Products.Any())
            return;

        // List of starter products for our liquor shop
        var products = new List<Product>
        {
            // Wine category
            new Product { Name = "Nederburg Baronne Red", Category = "Wine", Price = 119, AlcoholPercent = 13.5, VolumeMl = 750, Description = "Smooth South African red blend.", Stock = 20, ImageUrl = "/images/nederburg-baronne-red.jpeg" },
            new Product { Name = "J.C. Le Roux Sparkling", Category = "Wine", Price = 149, AlcoholPercent = 11.5, VolumeMl = 750, Description = "Sweet sparkling wine, perfect for celebrations.", Stock = 15, ImageUrl = "/images/jc-le-roux-sparkling.jpeg" },

            // Beer & Cider category
            new Product { Name = "Savanna Dry Cider", Category = "Cider", Price = 189, AlcoholPercent = 5.5, VolumeMl = 330, Description = "Crisp dry cider, 6-pack.", Stock = 30, ImageUrl = "/images/savanna-dry-cider.jpeg" },
            new Product { Name = "Castle Lager 6-Pack", Category = "Beer", Price = 129, AlcoholPercent = 5.0, VolumeMl = 340, Description = "South Africa's favourite lager.", Stock = 40, ImageUrl = "/images/castle-lager.jpeg" },
            new Product { Name = "Black Label 6-Pack", Category = "Beer", Price = 139, AlcoholPercent = 5.5, VolumeMl = 340, Description = "Bold and smooth lager.", Stock = 25, ImageUrl = "/images/black-label.jpeg" },

            // Spirits category
            new Product { Name = "KWV 3 Year Brandy", Category = "Spirits", Price = 259, AlcoholPercent = 40, VolumeMl = 750, Description = "Classic SA brandy, smooth and warm.", Stock = 12, ImageUrl = "/images/kwv-3-year-brandy.jpeg" },
            new Product { Name = "Gordon's Gin", Category = "Spirits", Price = 329, AlcoholPercent = 43, VolumeMl = 750, Description = "London dry gin, great with tonic.",  Stock = 10, ImageUrl = "/images/gordons-gin.jpeg" },
            new Product { Name = "Jameson Whiskey", Category = "Spirits", Price = 479, AlcoholPercent = 40, VolumeMl = 750, Description = "Triple distilled Irish whiskey.", Stock = 8, ImageUrl = "/images/jameson-whiskey.jpeg" },
            new Product { Name = "Smirnoff No.21 Vodka", Category = "Spirits", Price = 279, AlcoholPercent = 37.5, VolumeMl = 750, Description = "Clean, classic vodka.", Stock = 14, ImageUrl = "/images/smirnoff.jpeg" },
            new Product { Name = "Amarula Cream", Category = "Spirits", Price = 349, AlcoholPercent = 17, VolumeMl = 750, Description = "Creamy marula fruit liqueur." , Stock = 18, ImageUrl = "/images/amarula.jpeg" },
        };

        // Add all products to the database table
        db.Products.AddRange(products);

        // Save changes to shop.db file
        db.SaveChanges();
    }
}