using DataAccess.Contexts;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;

namespace FiyatDedektifi.Tests.Integration.Infrastructure;

/// <summary>
/// Test'e özgü WebApplicationFactory.
/// - Configuration override'ları environment variable ile yapılır çünkü Program.cs'te
///   JwtBearer setup'ı `builder.Configuration` üzerinden BUILD ÖNCESİ okunuyor.
///   ConfigureAppConfiguration callback'i build sırasında çalıştığı için o aşama çok geç kalır.
///   Env var'lar default ConfigurationManager source'larından biri olduğu için
///   `var builder = WebApplication.CreateBuilder(args)` çağrıldığı anda zaten configuration'a yüklü.
/// - Removes any IHostedService (so background tasks do not trigger automatically in tests).
/// </summary>
public class ApiFactory : WebApplicationFactory<Program>
{
    static ApiFactory()
    {
        // Process-wide env var'lar; tüm test'lerde aynı dummy değerler.
        Environment.SetEnvironmentVariable("TokenOptions__Audience", "test-aud");
        Environment.SetEnvironmentVariable("TokenOptions__Issuer", "test-iss");
        Environment.SetEnvironmentVariable("TokenOptions__AccessTokenExpiration", "60");
        Environment.SetEnvironmentVariable("TokenOptions__SecurityKey",
            "test-key-must-be-long-enough-for-hmac-signature-aaaaaaaaaaaaaaaaaa");
        Environment.SetEnvironmentVariable("TelegramBot__BotToken", "0:dummy");
        Environment.SetEnvironmentVariable("TelegramBot__BotUserName", "test_bot");
        Environment.SetEnvironmentVariable("TelegramBot__WebhookUrl", "https://example.test/webhook");
        Environment.SetEnvironmentVariable("AllowedOrigins__0", "http://localhost");
    }

    private readonly string _connectionString;

    public ApiFactory(string connectionString)
    {
        _connectionString = connectionString;
        // ConnectionString her ApiFactory ile farklı olabilir (testcontainers random port).
        Environment.SetEnvironmentVariable("ConnectionStrings__DefaultConnection", connectionString);
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Test");

        builder.ConfigureServices(services =>
        {
            // Mevcut DbContextOptions'ı sök, test connection string ile yeniden kur.
            // (env var ile zaten doğru connection geliyor ama burada explicit override de yaparız.)
            var descriptor = services.SingleOrDefault(d => d.ServiceType == typeof(DbContextOptions<AppDbContext>));
            if (descriptor != null) services.Remove(descriptor);
            services.AddDbContext<AppDbContext>(opt => opt.UseNpgsql(_connectionString));

            // Background worker'lar integration test'lerde sessize alınır
            services.RemoveAll<IHostedService>();
        });
    }
}
