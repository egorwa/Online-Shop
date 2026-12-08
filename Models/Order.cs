namespace LiquorShop.Models;

// Represents an order placed by a customer in the online shop.
public class Order
{
    public int Id { get; set; }
    public string CustomerName { get; set; } = "";
    public string Email { get; set; } = "";
    public string Address { get; set; } = "";
    public string DeliveryMethod { get; set; } = "";
    public decimal Total { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public string ItemsSummary { get; set; } = "";
}