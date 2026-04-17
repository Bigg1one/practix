namespace AutoSalonCatalog.Models;

public sealed class CarItem
{
    public int CarId { get; init; }

    public string Article { get; set; } = string.Empty;

    public string BrandName { get; set; } = string.Empty;

    public string ModelName { get; set; } = string.Empty;

    public string DisplayName => $"{BrandName} {ModelName}";

    public string ImageFileName { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public decimal Price { get; set; }

    public string ColorName { get; set; } = string.Empty;
}
