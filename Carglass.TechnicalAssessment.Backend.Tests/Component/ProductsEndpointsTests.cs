using Carglass.TechnicalAssessment.Backend.Dtos.Products;
using Microsoft.AspNetCore.Mvc;
using System.Net;
using System.Net.Http.Json;
using System.Text;

namespace Carglass.TechnicalAssessment.Backend.Tests.Component;

public class ProductsEndpointsTests : IClassFixture<ApiFactory>
{
    private readonly HttpClient _client;

    public ProductsEndpointsTests(ApiFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task Full_crud_flow_using_contract_json()
    {
        const string body = @"{
            ""id"" : 2222222,
            ""productName"" : ""Luna trasera"",
            ""productType"" : 12,
            ""numTerminal"" : 933933933,
            ""soldAt"" : ""2019-01-09 14:26:17""
        }";

        var created = await _client.PostAsync("/products", new StringContent(body, Encoding.UTF8, "application/json"));
        Assert.Equal(HttpStatusCode.Created, created.StatusCode);

        var json = await _client.GetStringAsync("/products/2222222");
        Assert.Contains("\"productName\":\"Luna trasera\"", json);
        Assert.Contains("\"soldAt\":\"2019-01-09 14:26:17\"", json);

        var product = (await _client.GetFromJsonAsync<ProductDto>("/products/2222222"))!;
        product.ProductName = "Luna trasera térmica";
        Assert.Equal(HttpStatusCode.OK, (await _client.PutAsJsonAsync("/products", product)).StatusCode);

        var all = await _client.GetFromJsonAsync<List<ProductDto>>("/products");
        Assert.Contains(all!, p => p.ProductName == "Luna trasera térmica");

        Assert.Equal(HttpStatusCode.OK, (await _client.DeleteAsJsonAsync("/products", product)).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await _client.GetAsync("/products/2222222")).StatusCode);
    }

    [Fact]
    public async Task Create_with_duplicated_id_returns_409()
    {
        var response = await _client.PostAsJsonAsync("/products", new ProductDto { Id = 1111111, ProductName = "Duplicado" });

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    [Fact]
    public async Task Create_without_name_returns_400()
    {
        var response = await _client.PostAsJsonAsync("/products", new ProductDto { Id = 3333333 });

        var problem = await response.Content.ReadFromJsonAsync<ValidationProblemDetails>();
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.True(problem!.Errors.ContainsKey(nameof(ProductDto.ProductName)));
    }
}
