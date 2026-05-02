using Testcontainers.PostgreSql;

namespace FiyatDedektifi.Tests.Integration.Infrastructure;

/// <summary>
/// Postgres container'ı test koleksiyonu boyunca tek sefer ayağa kaldırır.
/// xUnit ICollectionFixture ile share edilir; her test sınıfında yeniden başlatılmaz.
/// </summary>
public class DatabaseFixture : IAsyncLifetime
{
    public PostgreSqlContainer Container { get; } = new PostgreSqlBuilder()
        .WithImage("postgres:15-alpine")  // Üretim ile aynı major version
        .WithDatabase("fiyat_test")
        .WithUsername("test")
        .WithPassword("test")
        .Build();

    public string ConnectionString => Container.GetConnectionString();

    public async Task InitializeAsync() => await Container.StartAsync();

    public async Task DisposeAsync() => await Container.DisposeAsync();
}

[CollectionDefinition("postgres")]
public class PostgresCollection : ICollectionFixture<DatabaseFixture> { }
