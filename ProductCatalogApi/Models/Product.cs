using System.ComponentModel.DataAnnotations;

namespace ProductCatalogApi.Models;

public class Product
{
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? Description { get; set; }

    public decimal Price { get; set; }

    public int StockQuantity { get; set; }

    // Foreign key to Category
    public int CategoryId { get; set; }

    // Navigation property
    public Category? Category { get; set; }

    [MaxLength(100)]
    public string Brand { get; set; } = string.Empty;

    public bool IsAvailable { get; set; } = true;

    public DateTime CreatedAt { get; set; }
}