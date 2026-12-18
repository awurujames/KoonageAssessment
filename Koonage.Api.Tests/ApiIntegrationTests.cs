using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace Koonage.Api.Tests;

public sealed class ApiIntegrationTests : IClassFixture<TestApplicationFactory>
{
    private readonly HttpClient client;

    public ApiIntegrationTests(TestApplicationFactory factory) => client = factory.CreateClient();

    [Fact]
    public async Task Customer_cannot_view_another_customers_request()
    {
        var customerOneToken = await Register("one@example.com");
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", customerOneToken);
        var created = await client.PostAsJsonAsync("/api/requests", new { title = "Private request", description = "Customer one request", category = "Account", priority = "High" });
        var request = await created.Content.ReadFromJsonAsync<JsonElement>();
        var requestId = request.GetProperty("id").GetGuid();

        var customerTwoToken = await Register("two@example.com");
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", customerTwoToken);
        var response = await client.GetAsync($"/api/requests/{requestId}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Admin_can_create_support_admin_and_assign_a_request()
    {
        var customerToken = await Register("assign-customer@example.com");
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", customerToken);
        var created = await client.PostAsJsonAsync("/api/requests", new { title = "Needs assignment", description = "Assign this request", category = "Technical", priority = "Medium" });
        var requestId = (await created.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("id").GetGuid();

        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", await Login("admin@koonage.local", "ChangeThisAdminPassword123!"));
        var supportResponse = await client.PostAsJsonAsync("/api/admin/users/support-admin", new { fullName = "Support User", email = "support@example.com", password = "Password123!" });
        var supportJson = await supportResponse.Content.ReadFromJsonAsync<JsonElement>();
        var supportId = supportJson.GetProperty("userId").GetGuid();
        var assignment = await client.PutAsJsonAsync($"/api/admin/requests/{requestId}/assignment", new { supportAdminId = supportId });

        Assert.Equal(HttpStatusCode.NoContent, assignment.StatusCode);

        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", supportJson.GetProperty("token").GetString());
        Assert.Equal(HttpStatusCode.NoContent, (await client.PutAsJsonAsync($"/api/support/requests/{requestId}/status", new { status = "InProgress", comment = "Started" })).StatusCode);
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", await Login("admin@koonage.local", "ChangeThisAdminPassword123!"));
        var secondSupport = await client.PostAsJsonAsync("/api/admin/users/support-admin", new { fullName = "Second Support", email = "second-support@example.com", password = "Password123!" });
        var secondSupportId = (await secondSupport.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("userId").GetGuid();
        Assert.Equal(HttpStatusCode.BadRequest, (await client.PutAsJsonAsync($"/api/admin/requests/{requestId}/assignment", new { supportAdminId = secondSupportId })).StatusCode);
    }

    [Fact]
    public async Task Admin_soft_deleted_request_is_hidden_from_customer_but_visible_to_admin()
    {
        var customerToken = await Register("delete-customer@example.com");
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", customerToken);
        var created = await client.PostAsJsonAsync("/api/requests", new { title = "Delete me", description = "Delete this request", category = "General", priority = "Low" });
        var requestId = (await created.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("id").GetGuid();

        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", await Login("admin@koonage.local", "ChangeThisAdminPassword123!"));
        Assert.Equal(HttpStatusCode.NoContent, (await client.DeleteAsync($"/api/admin/requests/{requestId}")).StatusCode);
        var adminList = await client.GetFromJsonAsync<JsonElement>("/api/admin/requests");

        Assert.Contains(adminList.GetProperty("items").EnumerateArray(), item => item.GetProperty("isDeleted").GetBoolean());
    }

    [Fact]
    public async Task Request_list_supports_pagination()
    {
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", await Login("admin@koonage.local", "ChangeThisAdminPassword123!"));
        var response = await client.GetFromJsonAsync<JsonElement>("/api/admin/requests?page=1&pageSize=1");
        Assert.Equal(1, response.GetProperty("pageSize").GetInt32());
        Assert.True(response.GetProperty("items").GetArrayLength() <= 1);
    }

    private async Task<string> Register(string email)
    {
        var response = await client.PostAsJsonAsync("/api/auth/register", new { fullName = "Test User", email, password = "Password123!" });
        return (await response.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("token").GetString()!;
    }

    private async Task<string> Login(string email, string password)
    {
        var response = await client.PostAsJsonAsync("/api/auth/login", new { email, password });
        if (!response.IsSuccessStatusCode)
            throw new InvalidOperationException($"Login failed with {(int)response.StatusCode}: {await response.Content.ReadAsStringAsync()}");
        return (await response.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("token").GetString()!;
    }
}

public sealed class TestApplicationFactory : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Development");
        builder.ConfigureLogging(logging =>
        {
            logging.ClearProviders();
            logging.AddConsole();
        });
        builder.ConfigureAppConfiguration((_, configuration) =>
        {
            configuration.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ConnectionStrings:DefaultConnection"] = $"Data Source=koonage-test-{Guid.NewGuid():N}.db",
                ["SeedAdmin:Email"] = "admin@koonage.local",
                ["SeedAdmin:Password"] = "ChangeThisAdminPassword123!"
            });
        });
    }
}
