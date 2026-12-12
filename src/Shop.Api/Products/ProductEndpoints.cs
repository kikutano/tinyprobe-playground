namespace Shop.Api.Products;

public static class ProductEndpoints
{
    public static void MapProductEndpoints(this IEndpointRouteBuilder app)
    {
        var products = app.MapGroup("/products");

        // GET /products: every product of the catalog. The list comes in an envelope ({ items, total }) so that
        // filters and pages can be added later without changing its shape.
        products.MapGet("/", (ProductCatalog catalog) =>
        {
            var items = catalog.All();
            return Results.Ok(new ProductPage(items, items.Count));
        });
    }
}

/// <summary>A list of products: the items of this page and how many products match in all.</summary>
public sealed record ProductPage(IReadOnlyList<Product> Items, int Total);
