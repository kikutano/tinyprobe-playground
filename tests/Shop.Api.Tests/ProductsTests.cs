using System.Net;
using System.Text.Json;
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
}
