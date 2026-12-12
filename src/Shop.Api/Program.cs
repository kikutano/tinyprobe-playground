using Shop.Api.Products;

var builder = WebApplication.CreateBuilder(args);

// The shop keeps its data in memory: every start begins from the same catalog.
builder.Services.AddSingleton<ProductCatalog>();

var app = builder.Build();

app.MapProductEndpoints();

app.Run();

// Lets the tests start the app in memory (WebApplicationFactory<Program>).
public partial class Program;
