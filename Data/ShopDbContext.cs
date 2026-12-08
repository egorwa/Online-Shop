using Microsoft.EntityFrameworkCore;
using LiquorShop.Models;

namespace LiquorShop.Data;

// This class represents the database context for the Liquor Shop application.
public class ShopDbContext : DbContext
{
// Constructor that accepts DbContextOptions and passes them to the base class constructor.
    public ShopDbContext(DbContextOptions<ShopDbContext> options) : base(options) { }

// DbSet properties represent the tables in the database for Products and Orders.
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Order> Orders => Set<Order>();
}