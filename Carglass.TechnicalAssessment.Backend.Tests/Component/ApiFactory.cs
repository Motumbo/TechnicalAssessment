using Microsoft.AspNetCore.Mvc.Testing;
using System.Net.Http.Json;

namespace Carglass.TechnicalAssessment.Backend.Tests.Component;

/// <summary>
/// Levanta la API completa en memoria (controllers, middlewares, Autofac, AppServices y repositorios reales).
/// </summary>
public class ApiFactory : WebApplicationFactory<Program>
{ }

internal static class HttpClientExtensions
{
    public static Task<HttpResponseMessage> DeleteAsJsonAsync<T>(this HttpClient client, string uri, T body)
        => client.SendAsync(new HttpRequestMessage(HttpMethod.Delete, uri) { Content = JsonContent.Create(body) });
}
