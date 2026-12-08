using LiquorShop.Components; // For App component
using LiquorShop.Data;       // For ShopDbContext + DbInitializer
using Microsoft.EntityFrameworkCore; // For UseSqlite()
using LiquorShop.Services; // For CartService + AgeService

// This is the main entry point for the application
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();
builder.Services.AddDbContext<ShopDbContext>(options =>
    options.UseSqlite("Data Source=shop.db"));



// --- App state services ---
// Scoped = one instance per user connection, so carts don't mix
builder.Services.AddScoped<CartService>(); // Shopping cart
builder.Services.AddScoped<AgeService>();  // Age gate (18+ check)

/// --- Build the app ---
var app = builder.Build();


// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    // In production, use the error handler and HSTS for security
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

// In development, use the developer exception page for detailed error information
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
// app.UseHttpsRedirection();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

// --- Seed the database on startup ---
// Create a temporary scope to get the DbContext
using (var scope = app.Services.CreateScope())
{
    // Get the database context from dependency injection
    var db = scope.ServiceProvider.GetRequiredService<ShopDbContext>();

    // Call our Seed method to add products if empty
    DbInitializer.Seed(db);
}

app.Run();
