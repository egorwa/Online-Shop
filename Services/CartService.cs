using LiquorShop.Models;

namespace LiquorShop.Services;

// One item in the shopping cart
// We store the Product + how many the user wants
public class CartItem
{
    // The product that the user has added to the cart
    public Product Product { get; set; } = new();
    public int Quantity { get; set; } = 1;

    // Total for this line: Price x Quantity
    public decimal LineTotal => Product.Price * Quantity;
}

// This service lives for the whole user session (Singleton/Scoped)
// All pages use the SAME cart, so it stays when you navigate
public class CartService
{
    // List of items currently in cart - starts empty
    public List<CartItem> Items { get; private set; } = new();

    // Event: tells pages "cart changed, please re-render"
    public event Action? OnChange;

    // Add a product, or +1 if it's already in cart
    public void Add(Product product)
    {
        // Look for product already in cart
        var existing = Items.FirstOrDefault(i => i.Product.Id == product.Id);

        if (existing != null)
        {
            // Already there -> just increase quantity
            existing.Quantity++;
        }
        else
        {
            // New product -> add with quantity 1
            Items.Add(new CartItem { Product = product, Quantity = 1 });
        }

        // Notify all pages to update cart badge
        NotifyStateChanged();
    }

    // Remove one item completely
    public void Remove(int productId)
    {
        Items.RemoveAll(i => i.Product.Id == productId);
        NotifyStateChanged();
    }

    // Change quantity, e.g. from + / - buttons
    public void SetQuantity(int productId, int qty)
    {
        var item = Items.FirstOrDefault(i => i.Product.Id == productId);
        if (item != null)
        {
            // If qty 0 or less, remove it
            if (qty <= 0) Remove(productId);
            else item.Quantity = qty;
            NotifyStateChanged();
        }
    }

    // Total price of everything in cart
    public decimal Total => Items.Sum(i => i.LineTotal);

    // How many items total (for cart badge)
    public int Count => Items.Sum(i => i.Quantity);

    // Empty cart after checkout
    public void Clear()
    {
        Items.Clear();
        NotifyStateChanged();
    }

    // Helper to fire OnChange event
    private void NotifyStateChanged() => OnChange?.Invoke();
}