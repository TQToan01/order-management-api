using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace OrderManagement.Api.IntegrationTests.Infrastructure;

internal static class HttpResponseAssertions
{
    public static async Task<T> ShouldHaveStatusAndBody<T>(this HttpResponseMessage response, HttpStatusCode status)
    {
        response.StatusCode.Should().Be(status, await response.Content.ReadAsStringAsync());
        var body = await response.Content.ReadFromJsonAsync<T>();
        return body!;
    }

    public static async Task ShouldBeProblem(this HttpResponseMessage response, HttpStatusCode status, string code)
    {
        response.StatusCode.Should().Be(status, await response.Content.ReadAsStringAsync());
        response.Content.Headers.ContentType!.MediaType.Should().Be("application/problem+json");

        using var problem = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        problem.RootElement.GetProperty("code").GetString().Should().Be(code);
        problem.RootElement.GetProperty("traceId").GetString().Should().NotBeNullOrWhiteSpace();
    }
}
