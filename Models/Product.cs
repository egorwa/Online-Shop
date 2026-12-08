namespace LiquorShop.Models;

// Represents a product available for sale in the online shop.
public class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Category { get; set; } = ""; // Wine, Beer, Spirits, Cider
    public decimal Price { get; set; }
    public double AlcoholPercent { get; set; }
    public int VolumeMl { get; set; }
    public string Description { get; set; } = "";
    public string ImageEmoji { get; set; } = "🍷"; 
    public int Stock { get; set; }
    public string AgeRestriction { get; set; } = "18+";
    public string ImageUrl { get; set; } = ""; // URL to product image
}