using Carglass.TechnicalAssessment.Backend.Dtos.Clients;
using Microsoft.AspNetCore.Mvc;
using System.Net;
using System.Net.Http.Json;

namespace Carglass.TechnicalAssessment.Backend.Tests.Component;

/// <summary>
/// Flujo completo endpoint → AppService → Repository, sin mocks.
/// </summary>
public class ClientsEndpointsTests : IClassFixture<ApiFactory>
{
    private readonly HttpClient _client;

    public ClientsEndpointsTests(ApiFactory factory)
    {
        _client = factory.CreateClient();
    }

    private static ClientDto NewClient(int id, string docNum, string docType = "nif") => new()
    {
        Id = id,
        DocType = docType,
        DocNum = docNum,
        Email = $"client{id}@sample.com",
        GivenName = "Nombre",
        FamilyName1 = "Apellido",
        Phone = "600000000"
    };

    [Fact]
    public async Task Full_crud_flow()
    {
        var client = NewClient(100, "10000000A");

        // Create
        var created = await _client.PostAsJsonAsync("/clients", client);
        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        Assert.EndsWith("/clients/100", created.Headers.Location!.ToString());

        // Read
        var read = await _client.GetFromJsonAsync<ClientDto>("/clients/100");
        Assert.Equal("10000000A", read!.DocNum);

        var all = await _client.GetFromJsonAsync<List<ClientDto>>("/clients");
        Assert.Contains(all!, c => c.Id == 100);

        // Update
        client.Email = "nuevo@sample.com";
        var updated = await _client.PutAsJsonAsync("/clients", client);
        Assert.Equal(HttpStatusCode.OK, updated.StatusCode);
        Assert.Equal("nuevo@sample.com", (await _client.GetFromJsonAsync<ClientDto>("/clients/100"))!.Email);

        // Delete
        var deleted = await _client.DeleteAsJsonAsync("/clients", client);
        Assert.Equal(HttpStatusCode.OK, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await _client.GetAsync("/clients/100")).StatusCode);
    }

    [Fact]
    public async Task Seed_client_is_serialized_as_expected()
    {
        var json = await _client.GetStringAsync("/clients/1");

        Assert.Contains("\"docType\":\"nif\"", json);
        Assert.Contains("\"docNum\":\"11223344E\"", json);
        Assert.Contains("\"familyName1\":\"Romani\"", json);
    }

    [Fact]
    public async Task Create_with_duplicated_id_returns_409()
    {
        var response = await _client.PostAsJsonAsync("/clients", NewClient(1, "20000000B"));

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    [Fact]
    public async Task Create_with_duplicated_doc_num_returns_409()
    {
        var response = await _client.PostAsJsonAsync("/clients", NewClient(101, "11223344E"));

        var problem = await response.Content.ReadFromJsonAsync<ProblemDetails>();
        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.Contains("número de documento", problem!.Detail);
    }

    [Fact]
    public async Task Create_with_invalid_nif_returns_400_with_errors()
    {
        var response = await _client.PostAsJsonAsync("/clients", NewClient(102, "1234"));

        var problem = await response.Content.ReadFromJsonAsync<ValidationProblemDetails>();
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.True(problem!.Errors.ContainsKey(nameof(ClientDto.DocNum)));
    }

    [Fact]
    public async Task Create_with_nie_skips_nif_format()
    {
        var response = await _client.PostAsJsonAsync("/clients", NewClient(103, "X1234567L", docType: "nie"));

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    [Fact]
    public async Task Update_and_delete_missing_client_return_404()
    {
        Assert.Equal(HttpStatusCode.NotFound, (await _client.PutAsJsonAsync("/clients", NewClient(999, "99999999Z"))).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await _client.DeleteAsJsonAsync("/clients", NewClient(999, "99999999Z"))).StatusCode);
    }
}
