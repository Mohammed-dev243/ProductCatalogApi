using System.ComponentModel.DataAnnotations;

namespace ProductCatalogApi.DTOs;

public class CreateProductDto
{
    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? Description { get; set; }

    [Range(0, double.MaxValue)]
    public decimal Price { get; set; }

    [Range(0, int.MaxValue)]
    public int StockQuantity { get; set; }

    public int CategoryId { get; set; }

    [MaxLength(100)]
    public string Brand { get; set; } = string.Empty;

    public bool IsAvailable { get; set; } = true;
}