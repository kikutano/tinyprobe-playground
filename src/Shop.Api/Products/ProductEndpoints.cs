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

        // POST /products: a new product, 201 with its location. Values that break the rules answer 422 with the errors
        // by field; a body that is not JSON, or a value of the wrong type ("price": "cheap"), does not bind and answers
        // 400 with a problem body (Program.cs).
        products.MapPost("/", (ProductCatalog catalog, NewProduct body) =>
        {
            var errors = body.Validate();
            if (errors.Count > 0) return Results.ValidationProblem(errors, statusCode: StatusCodes.Status422UnprocessableEntity);

            var product = catalog.Add(body.Name!.Trim(), body.Category!.ToLowerInvariant(), body.Price!.Value,
                body.Currency ?? NewProduct.DefaultCurrency, body.Stock ?? 0);
            return Results.Created($"/products/{product.Id}", product);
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

/// <summary>
/// The body of POST /products. Every field is nullable, so that a missing one is a broken rule (422) like a wrong one,
/// not a body that does not bind (400). The currency and the stock are optional: EUR and 0.
/// </summary>
public sealed record NewProduct(string? Name, string? Category, decimal? Price, string? Currency, int? Stock)
{
    public const int MaxNameLength = 100;
    public const string DefaultCurrency = "EUR";

    /// <summary>The broken rules, by field (as the JSON names them); empty when the product can be added.</summary>
    public Dictionary<string, string[]> Validate()
    {
        var errors = new Dictionary<string, string[]>();
        if (string.IsNullOrWhiteSpace(Name)) errors["name"] = ["The name is required."];
        else if (Name.Trim().Length > MaxNameLength) errors["name"] = [$"The name has at most {MaxNameLength} characters."];

        if (Category is null) errors["category"] = ["The category is required."];
        else if (!ProductCatalog.Categories.Contains(Category, StringComparer.OrdinalIgnoreCase))
            errors["category"] = [$"The category is one of {string.Join(", ", ProductCatalog.Categories)}."];

        if (Price is null) errors["price"] = ["The price is required."];
        else if (Price <= 0) errors["price"] = ["The price is above 0."];
        else if (decimal.Round(Price.Value, 2) != Price) errors["price"] = ["The price has at most two decimals."];

        if (Currency is not null && Currency != DefaultCurrency) errors["currency"] = [$"The shop sells in {DefaultCurrency} only."];
        if (Stock < 0) errors["stock"] = ["The stock is 0 or more."];
        return errors;
    }
}
