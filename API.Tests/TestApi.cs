using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;

namespace API.Tests
{
    /// <summary>The real API in memory, on its own new SQLite file with the sample members.</summary>
    public sealed class TestApi : WebApplicationFactory<Program>
    {
        private readonly string _database = Path.Combine(Path.GetTempPath(), $"datingapp-{Guid.NewGuid()}.db");

        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.UseEnvironment("Development");
            builder.UseSetting("ConnectionStrings:DefaultConnection", $"Data source={_database}");
        }

        public async Task<HttpClient> SignIn(string username)
        {
            var client = CreateClient();
            var response = await client.PostAsJsonAsync("api/account/login", new { username, password = "Pa$$w0rd" });
            var user = await response.EnsureSuccessStatusCode().Content.ReadFromJsonAsync<JsonElement>();
            client.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", user.GetProperty("token").GetString());
            return client;
        }

        protected override void Dispose(bool disposing)
        {
            base.Dispose(disposing);
            SqliteConnection.ClearAllPools();
            File.Delete(_database);
        }
    }
}
