using Microsoft.EntityFrameworkCore;
using ProductCatalogApi.Models;

namespace ProductCatalogApi.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Product> Products { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Product>().HasData(
   new Product
   {
       Id = 1,
       Name = "iPhone 16",
       Description = "Apple smartphone",
       Price = 999.99m,
       StockQuantity = 20,
       Category = "Phones",
       Brand = "Apple",
       IsAvailable = true,
       CreatedAt = new DateTime(2026, 7, 12)
   },
new Product
{
    Id = 2,
    Name = "Galaxy S25",
    Description = "Samsung flagship phone",
    Price = 899.99m,
    StockQuantity = 15,
    Category = "Phones",
    Brand = "Samsung",
    IsAvailable = true,
    CreatedAt = new DateTime(2026, 7, 12)
},
new Product
{
    Id = 3,
    Name = "Dell XPS 15",
    Description = "High-performance laptop",
    Price = 1799.99m,
    StockQuantity = 8,
    Category = "Laptops",
    Brand = "Dell",
    IsAvailable = true,
    CreatedAt = new DateTime(2026, 7, 12)
}
        );

        base.OnModelCreating(modelBuilder);
    }
}