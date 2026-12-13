using Shop.Api.Products;

var builder = WebApplication.CreateBuilder(args);

// The shop keeps its data in memory: every start begins from the same catalog.
builder.Services.AddSingleton<ProductCatalog>();
// Errors answer with a problem body (application/problem+json, RFC 9457), as ASP.NET does for validation.
builder.Services.AddProblemDetails();

var app = builder.Build();

// The errors that have no body of their own get a problem body too. A query value that does not bind (page=abc) throws
// in Development, where the developer exception page answers, and outside it answers an empty 400; a path that matches
// no route (/products/abc) answers an empty 404. The exception handler and the status code pages fill them in.
if (!app.Environment.IsDevelopment()) app.UseExceptionHandler();
app.UseStatusCodePages();

app.MapProductEndpoints();

app.Run();

// Lets the tests start the app in memory (WebApplicationFactory<Program>).
public partial class Program;
