using System.Net;
using System.Text.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;

namespace Shop.Api.Tests;

public sealed class ProductsTests(WebApplicationFactory<Program> factory) : IClassFixture<WebApplicationFactory<Program>>
{
    [Fact]
    public async Task ListProducts_ReturnsTheCatalogInAnEnvelope()
    {
        var response = await factory.CreateClient().GetAsync("/products");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        var items = json.RootElement.GetProperty("items");
        Assert.Equal(8, json.RootElement.GetProperty("total").GetInt32());
        Assert.Equal(8, items.GetArrayLength());
        var first = items[0];
        Assert.Equal(1, first.GetProperty("id").GetInt32());
        Assert.Equal("Ceramic mug", first.GetProperty("name").GetString());
        Assert.Equal(12.50m, first.GetProperty("price").GetDecimal());
        Assert.Equal("EUR", first.GetProperty("currency").GetString());
    }

    [Fact]
    public async Task ListProducts_FiltersByCategoryAndText()
    {
        using var json = await GetJson("/products?category=coffee&q=beans");

        Assert.Equal(2, json.RootElement.GetProperty("total").GetInt32());
        var names = json.RootElement.GetProperty("items").EnumerateArray().Select(p => p.GetProperty("name").GetString()).ToList();
        Assert.Equal(["Ethiopia coffee beans, 250 g", "Colombia coffee beans, 1 kg"], names);
    }

    [Fact]
    public async Task ListProducts_FiltersByPriceAndStock()
    {
        using var json = await GetJson("/products?minPrice=10&maxPrice=20&inStock=true");

        var ids = json.RootElement.GetProperty("items").EnumerateArray().Select(p => p.GetProperty("id").GetInt32()).ToList();
        Assert.Equal([1], ids);
    }

    [Fact]
    public async Task ListProducts_ReturnsOnePageAndTheTotal()
    {
        using var json = await GetJson("/products?page=3&pageSize=3");

        Assert.Equal(8, json.RootElement.GetProperty("total").GetInt32());
        Assert.Equal(3, json.RootElement.GetProperty("page").GetInt32());
        Assert.Equal(3, json.RootElement.GetProperty("pageSize").GetInt32());
        var ids = json.RootElement.GetProperty("items").EnumerateArray().Select(p => p.GetProperty("id").GetInt32()).ToList();
        Assert.Equal([7, 8], ids);
    }

    [Theory]
    [InlineData("/products?page=4&pageSize=3")]
    [InlineData("/products?page=2147483647&pageSize=50")]
    public async Task ListProducts_PastTheLastPage_ReturnsNoItemsAndTheTotal(string url)
    {
        using var json = await GetJson(url);

        Assert.Equal(8, json.RootElement.GetProperty("total").GetInt32());
        Assert.Equal(0, json.RootElement.GetProperty("items").GetArrayLength());
    }

    [Theory]
    [InlineData("/products?page=0", "page")]
    [InlineData("/products?pageSize=51", "pageSize")]
    [InlineData("/products?minPrice=30&maxPrice=10", "minPrice")]
    public async Task ListProducts_RejectsAWrongPageOrPriceRange(string url, string field)
    {
        var response = await factory.CreateClient().GetAsync(url);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        Assert.True(json.RootElement.GetProperty("errors").TryGetProperty(field, out _));
    }

    [Fact]
    public async Task GetProduct_ReturnsTheProduct()
    {
        using var json = await GetJson("/products/5");

        Assert.Equal("Hand grinder", json.RootElement.GetProperty("name").GetString());
        Assert.Equal(54.00m, json.RootElement.GetProperty("price").GetDecimal());
    }

    [Fact]
    public async Task GetProduct_AnswersNotFoundWithAProblem()
    {
        var response = await factory.CreateClient().GetAsync("/products/99");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        Assert.Equal("Product not found", json.RootElement.GetProperty("title").GetString());
    }

    // In Development and in Production alike: in Development a value that does not bind throws, in Production it does not.
    [Theory]
    [InlineData("Development", "/products?inStock=yes", HttpStatusCode.BadRequest)]
    [InlineData("Development", "/products?page=abc", HttpStatusCode.BadRequest)]
    [InlineData("Development", "/products/abc", HttpStatusCode.NotFound)]
    [InlineData("Production", "/products?inStock=yes", HttpStatusCode.BadRequest)]
    [InlineData("Production", "/products?page=abc", HttpStatusCode.BadRequest)]
    [InlineData("Production", "/products/abc", HttpStatusCode.NotFound)]
    public async Task AValueThatIsNotANumberOrABoolean_AnswersWithAProblem(string environment, string url, HttpStatusCode status)
    {
        var client = factory.WithWebHostBuilder(builder => builder.UseEnvironment(environment)).CreateClient();
        var response = await client.GetAsync(url);

        Assert.Equal(status, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        Assert.Equal((int)status, json.RootElement.GetProperty("status").GetInt32());
    }

    private async Task<JsonDocument> GetJson(string url)
    {
        var response = await factory.CreateClient().GetAsync(url);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return JsonDocument.Parse(await response.Content.ReadAsStringAsync());
    }
}
