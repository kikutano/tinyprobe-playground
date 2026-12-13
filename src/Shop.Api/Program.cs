using Shop.Api.Products;

var builder = WebApplication.CreateBuilder(args);

// The shop keeps its data in memory: every start begins from the same catalog.
builder.Services.AddSingleton<ProductCatalog>();
// Errors answer with a problem body (application/problem+json, RFC 9457), as ASP.NET does for validation.
builder.Services.AddProblemDetails();

var app = builder.Build();

app.MapProductEndpoints();

app.Run();

// Lets the tests start the app in memory (WebApplicationFactory<Program>).
public partial class Program;
