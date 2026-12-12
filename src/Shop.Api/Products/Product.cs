namespace Shop.Api.Products;

/// <summary>A product of the shop. Prices are in the currency given, with two decimals.</summary>
public sealed record Product(int Id, string Name, string Category, decimal Price, string Currency, int Stock);
