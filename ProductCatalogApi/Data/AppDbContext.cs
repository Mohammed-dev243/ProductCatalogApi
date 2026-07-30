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
<<<<<<< HEAD
    public DbSet<Category> Categories { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Seed categories
        modelBuilder.Entity<Category>().HasData(
            new Category { Id = 1, Name = "Phones" },
            new Category { Id = 2, Name = "Laptops" }
        );

        // Seed products with CategoryId
        modelBuilder.Entity<Product>().HasData(
            new Product
            {
                Id = 1,
                Name = "iPhone 16",
                Description = "Apple smartphone",
                Price = 999.99m,
                StockQuantity = 20,
                CategoryId = 1,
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
                CategoryId = 1,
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
                CategoryId = 2,
                Brand = "Dell",
                IsAvailable = true,
                CreatedAt = new DateTime(2026, 7, 12)
            }
=======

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
>>>>>>> 26fb1ebaa7fa07d6ac1e8e8436b80c253de6b25e
        );

        base.OnModelCreating(modelBuilder);
    }
}