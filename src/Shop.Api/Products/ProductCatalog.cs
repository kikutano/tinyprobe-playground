namespace Shop.Api.Products;

/// <summary>The products of the shop, in memory.</summary>
public sealed class ProductCatalog
{
    private readonly List<Product> _products =
    [
        new(1, "Ceramic mug", "kitchen", 12.50m, "EUR", 40),
        new(2, "Pour-over kettle", "kitchen", 39.90m, "EUR", 12),
        new(3, "Ethiopia coffee beans, 250 g", "coffee", 9.80m, "EUR", 120),
        new(4, "Paper filters, 100 pieces", "coffee", 4.20m, "EUR", 300),
        new(5, "Hand grinder", "kitchen", 54.00m, "EUR", 7),
        new(6, "Travel tumbler", "outdoor", 21.00m, "EUR", 25),
        new(7, "Espresso cups, set of 2", "kitchen", 16.40m, "EUR", 0),
        new(8, "Colombia coffee beans, 1 kg", "coffee", 31.50m, "EUR", 18),
    ];

    public IReadOnlyList<Product> All() => _products;

    public Product? Get(int id) => _products.Find(p => p.Id == id);

    /// <summary>The products that match every filter given, in the catalog's order. A null filter matches all.</summary>
    public IReadOnlyList<Product> Find(string? category, string? text, decimal? minPrice, decimal? maxPrice, bool? inStock) =>
        _products
            .Where(p => category is null || string.Equals(p.Category, category, StringComparison.OrdinalIgnoreCase))
            .Where(p => text is null || p.Name.Contains(text, StringComparison.OrdinalIgnoreCase))
            .Where(p => minPrice is null || p.Price >= minPrice)
            .Where(p => maxPrice is null || p.Price <= maxPrice)
            .Where(p => inStock is null || (p.Stock > 0) == inStock)
            .ToList();
}
