using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using NewtonsBiograf.API.Data;

namespace NewtonsBiograf.Tests;

// Hosts the real API (routing, model validation, JWT auth, role checks) against a private
// in-memory SQLite database, so each test class starts from the same seeded data
// (admin/staff/customer users plus DbInitializer's movies, auditoriums and showtimes).
public class CinemaApiFactory : WebApplicationFactory<Program>
{
    public const string AdminEmail = "admin@newtonsbiograf.com";
    public const string AdminPassword = "Admin123!";
    public const string StaffEmail = "staff@newtonsbiograf.com";
    public const string StaffPassword = "Staff123!";
    public const string CustomerEmail = "customer@newtonsbiograf.com";
    public const string CustomerPassword = "Customer123!";

    // The in-memory database only lives as long as this connection stays open.
    private readonly SqliteConnection _connection = new("DataSource=:memory:");

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        _connection.Open();

        // Not part of appsettings.json (it is a secret), so supply one for the test host.
        builder.UseSetting("Jwt:Secret", "ThisIsALongTestSecretKey123456789");

        builder.ConfigureServices(services =>
        {
            services.RemoveAll<DbContextOptions<CinemaDbContext>>();
            services.AddDbContext<CinemaDbContext>(options => options.UseSqlite(_connection));

            // Program.cs seeds roles and data on startup but never creates the schema,
            // so create it here before that seeding runs.
            var schemaOptions = new DbContextOptionsBuilder<CinemaDbContext>().UseSqlite(_connection).Options;
            using var schemaContext = new CinemaDbContext(schemaOptions);
            schemaContext.Database.EnsureCreated();
        });
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        if (disposing) _connection.Dispose();
    }

    // Runs a block against a fresh DbContext, to check what was actually written to the database.
    public async Task<T> QueryDbAsync<T>(Func<CinemaDbContext, Task<T>> query)
    {
        using var scope = Services.CreateScope();
        return await query(scope.ServiceProvider.GetRequiredService<CinemaDbContext>());
    }

    public async Task ExecuteDbAsync(Func<CinemaDbContext, Task> action)
    {
        using var scope = Services.CreateScope();
        await action(scope.ServiceProvider.GetRequiredService<CinemaDbContext>());
    }

    // Logs in through the real /api/auth/login endpoint and returns a client that sends the JWT.
    public async Task<HttpClient> CreateClientForAsync(string email, string password)
    {
        var client = CreateClient();
        var response = await client.PostAsJsonAsync("/api/auth/login", new { email, password });
        response.EnsureSuccessStatusCode();

        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        var token = body.GetProperty("token").GetString();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        return client;
    }

    public Task<HttpClient> CreateAdminClientAsync() => CreateClientForAsync(AdminEmail, AdminPassword);
    public Task<HttpClient> CreateStaffClientAsync() => CreateClientForAsync(StaffEmail, StaffPassword);
    public Task<HttpClient> CreateCustomerClientAsync() => CreateClientForAsync(CustomerEmail, CustomerPassword);
}