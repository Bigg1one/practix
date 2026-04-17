namespace FlowerBoutique.Models;

public sealed class ProductItem
{
    public int ProductId { get; init; }
    public string ProductName { get; set; } = string.Empty;
    public string ImageFileName { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; }
}
