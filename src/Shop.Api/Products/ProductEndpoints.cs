namespace Shop.Api.Products;

public static class ProductEndpoints
{
    /// <summary>The largest page a client can ask for: a list never sends the whole catalog of a big shop at once.</summary>
    public const int MaxPageSize = 50;

    public static void MapProductEndpoints(this IEndpointRouteBuilder app)
    {
        var products = app.MapGroup("/products");

        // GET /products: the catalog, filtered and one page at a time. Every filter is optional; the envelope says
        // how many products match in all, so a client knows how many pages there are.
        products.MapGet("/", (ProductCatalog catalog, [AsParameters] ProductQuery query) =>
        {
            var page = query.Page ?? 1;
            var pageSize = query.PageSize ?? 20;
            var errors = new Dictionary<string, string[]>();
            if (page < 1) errors["page"] = ["The page starts at 1."];
            if (pageSize < 1 || pageSize > MaxPageSize) errors["pageSize"] = [$"The page size goes from 1 to {MaxPageSize}."];
            if (query.MinPrice > query.MaxPrice) errors["minPrice"] = ["The minimum price is above the maximum price."];
            if (errors.Count > 0) return Results.ValidationProblem(errors);

            var matching = catalog.Find(query.Category, query.Q, query.MinPrice, query.MaxPrice, query.InStock);
            // The offset as a long: for a very large page, (page - 1) * pageSize overflows an int, and Skip would take a
            // negative count as 0 and answer the first page.
            var skip = (int)Math.Min((long)(page - 1) * pageSize, matching.Count);
            var items = matching.Skip(skip).Take(pageSize).ToList();
            return Results.Ok(new ProductPage(items, matching.Count, page, pageSize));
        });

        // GET /products/{id}: one product, or 404 with a problem body (RFC 9457) that says which id was not found.
        products.MapGet("/{id:int}", (ProductCatalog catalog, int id) =>
            catalog.Get(id) is { } product
                ? Results.Ok(product)
                : Results.Problem(statusCode: StatusCodes.Status404NotFound, title: "Product not found", detail: $"No product has the id {id}."));
    }
}

/// <summary>The filters and the page of GET /products, all optional.</summary>
public sealed record ProductQuery(string? Category, string? Q, decimal? MinPrice, decimal? MaxPrice, bool? InStock, int? Page, int? PageSize);

/// <summary>A page of products: its items, how many products match in all, and which page this is.</summary>
public sealed record ProductPage(IReadOnlyList<Product> Items, int Total, int Page, int PageSize);
