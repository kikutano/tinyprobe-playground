using System.Net;
using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;

namespace Shop.Api.Tests;

// A class of its own, so its own app: the products it creates do not change the catalog that ProductsTests counts.
public sealed class CreateProductTests(WebApplicationFactory<Program> factory) : IClassFixture<WebApplicationFactory<Program>>
{
    [Fact]
    public async Task CreateProduct_AnswersCreatedWithItsLocation_AndTheProductCanBeRead()
    {
        var client = factory.CreateClient();

        var response = await client.PostAsync("/products", Json("""
            { "name": "  Moka pot, 3 cups ", "category": "Kitchen", "price": 29.90, "currency": "EUR", "stock": 5 }
            """));

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        using var created = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        var id = created.RootElement.GetProperty("id").GetInt32();
        Assert.True(id > 8);
        Assert.Equal($"/products/{id}", response.Headers.Location?.OriginalString);
        Assert.Equal("Moka pot, 3 cups", created.RootElement.GetProperty("name").GetString());
        Assert.Equal("kitchen", created.RootElement.GetProperty("category").GetString());
        Assert.Equal(29.90m, created.RootElement.GetProperty("price").GetDecimal());
        Assert.Equal(5, created.RootElement.GetProperty("stock").GetInt32());

        var read = await client.GetAsync($"/products/{id}");
        Assert.Equal(HttpStatusCode.OK, read.StatusCode);
        using var json = JsonDocument.Parse(await read.Content.ReadAsStringAsync());
        Assert.Equal("Moka pot, 3 cups", json.RootElement.GetProperty("name").GetString());
    }

    [Fact]
    public async Task CreateProduct_DefaultsTheCurrencyAndTheStock()
    {
        var response = await factory.CreateClient().PostAsync("/products", Json("""
            { "name": "Camping stove", "category": "outdoor", "price": 45 }
            """));

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        Assert.Equal("EUR", json.RootElement.GetProperty("currency").GetString());
        Assert.Equal(0, json.RootElement.GetProperty("stock").GetInt32());
    }

    public static TheoryData<string, string> BrokenRules => new()
    {
        { """{ "category": "kitchen", "price": 10 }""", "name" },
        { """{ "name": "  ", "category": "kitchen", "price": 10 }""", "name" },
        { $$"""{ "name": "{{new string('x', 101)}}", "category": "kitchen", "price": 10 }""", "name" },
        { """{ "name": "Tent", "price": 10 }""", "category" },
        { """{ "name": "Tent", "category": "camping", "price": 10 }""", "category" },
        { """{ "name": "Tent", "category": "outdoor" }""", "price" },
        { """{ "name": "Tent", "category": "outdoor", "price": 0 }""", "price" },
        { """{ "name": "Tent", "category": "outdoor", "price": 9.999 }""", "price" },
        { """{ "name": "Tent", "category": "outdoor", "price": 10, "currency": "USD" }""", "currency" },
        { """{ "name": "Tent", "category": "outdoor", "price": 10, "stock": -1 }""", "stock" },
    };

    [Theory]
    [MemberData(nameof(BrokenRules))]
    public async Task CreateProduct_RefusesValuesThatBreakTheRules_WithTheFieldInError(string body, string field)
    {
        var client = factory.CreateClient();

        var response = await client.PostAsync("/products", Json(body));

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        Assert.Equal(422, json.RootElement.GetProperty("status").GetInt32());
        Assert.Equal([field], json.RootElement.GetProperty("errors").EnumerateObject().Select(p => p.Name));

        // Nothing was added: the catalog has no product named Tent.
        using var tents = JsonDocument.Parse(await client.GetStringAsync("/products?q=Tent"));
        Assert.Equal(0, tents.RootElement.GetProperty("total").GetInt32());
    }

    // In Development and in Production alike: in Development a body that does not bind throws, in Production it does not.
    [Theory]
    [InlineData("Development", "not json")]
    [InlineData("Development", """{ "name": "Tent", "category": "outdoor", "price": "cheap" }""")]
    [InlineData("Development", """{ "name": "Tent", "category": "outdoor", "price": 10, "stock": 1.5 }""")]
    [InlineData("Development", "")]
    [InlineData("Production", "not json")]
    [InlineData("Production", """{ "name": "Tent", "category": "outdoor", "price": "cheap" }""")]
    [InlineData("Production", """{ "name": "Tent", "category": "outdoor", "price": 10, "stock": 1.5 }""")]
    [InlineData("Production", "")]
    public async Task CreateProduct_RefusesABodyThatDoesNotBind_WithAProblem(string environment, string body)
    {
        var client = factory.WithWebHostBuilder(builder => builder.UseEnvironment(environment)).CreateClient();

        var response = await client.PostAsync("/products", Json(body));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        Assert.Equal(400, json.RootElement.GetProperty("status").GetInt32());
    }

    private static StringContent Json(string body) => new(body, Encoding.UTF8, "application/json");
}
