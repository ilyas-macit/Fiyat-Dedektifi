using System.Net;
using System.Net.Http.Json;
using Business.Dtos;
using Entities.Enums;
using FiyatDedektifi.Tests.Integration.Infrastructure;
using FluentAssertions;

namespace FiyatDedektifi.Tests.Integration.Rules;

[Collection("postgres")]
public class RulesApiTests : IAsyncLifetime
{
    private readonly DatabaseFixture _db;
    private ApiFactory _factory = null!;

    public RulesApiTests(DatabaseFixture db) => _db = db;

    public Task InitializeAsync()
    {
        _factory = new ApiFactory(_db.ConnectionString);
        return Task.CompletedTask;
    }

    public Task DisposeAsync() { _factory.Dispose(); return Task.CompletedTask; }

    [Fact]
    public async Task Create_then_get_returns_rule_for_product()
    {
        using var client = _factory.CreateClient();
        await client.RegisterAndAuthorizeAsync();
        var productId = await CreateProductAsync(client);

        var createDto = new { ProductId = productId, RuleType = (int)RuleType.PercentageDrop, Value = 10m };
        var create = await client.PostAsJsonAsync("/api/rules", createDto);
        create.StatusCode.Should().Be(HttpStatusCode.OK);

        var list = await client.GetFromJsonAsync<List<RuleResponse>>($"/api/products/{productId}/rules");
        list.Should().NotBeNull();
        list!.Should().ContainSingle(r => r.RuleType == RuleType.PercentageDrop && r.Value == 10m && r.IsActive);
    }

    [Fact]
    public async Task Toggle_flips_IsActive()
    {
        using var client = _factory.CreateClient();
        await client.RegisterAndAuthorizeAsync();
        var productId = await CreateProductAsync(client);
        var ruleId = await CreateRuleAsync(client, productId, RuleType.TargetPrice, 100m);

        var toggle = await client.PatchAsync($"/api/rules/{ruleId}/toggle", null);
        toggle.StatusCode.Should().Be(HttpStatusCode.OK);

        var list = await client.GetFromJsonAsync<List<RuleResponse>>($"/api/products/{productId}/rules");
        list!.Single(r => r.Id == ruleId).IsActive.Should().BeFalse();

        await client.PatchAsync($"/api/rules/{ruleId}/toggle", null);
        var listAfter = await client.GetFromJsonAsync<List<RuleResponse>>($"/api/products/{productId}/rules");
        listAfter!.Single(r => r.Id == ruleId).IsActive.Should().BeTrue();
    }

    [Fact]
    public async Task Update_changes_rule_fields()
    {
        using var client = _factory.CreateClient();
        await client.RegisterAndAuthorizeAsync();
        var productId = await CreateProductAsync(client);
        var ruleId = await CreateRuleAsync(client, productId, RuleType.PercentageDrop, 5m);

        var updateDto = new { RuleType = (int)RuleType.TargetPrice, Value = 250m, IsActive = false };
        var update = await client.PutAsJsonAsync($"/api/rules/{ruleId}", updateDto);
        update.StatusCode.Should().Be(HttpStatusCode.OK);

        var list = await client.GetFromJsonAsync<List<RuleResponse>>($"/api/products/{productId}/rules");
        var found = list!.Single(r => r.Id == ruleId);
        found.RuleType.Should().Be(RuleType.TargetPrice);
        found.Value.Should().Be(250m);
        found.IsActive.Should().BeFalse();
    }

    [Fact]
    public async Task Delete_removes_rule()
    {
        using var client = _factory.CreateClient();
        await client.RegisterAndAuthorizeAsync();
        var productId = await CreateProductAsync(client);
        var ruleId = await CreateRuleAsync(client, productId, RuleType.EveryChange, 0m);

        var del = await client.DeleteAsync($"/api/rules/{ruleId}");
        del.StatusCode.Should().Be(HttpStatusCode.NoContent);

        var list = await client.GetFromJsonAsync<List<RuleResponse>>($"/api/products/{productId}/rules");
        list!.Should().BeEmpty();
    }

    [Fact]
    public async Task User_cannot_create_rule_on_another_users_product()
    {
        using var clientA = _factory.CreateClient();
        await clientA.RegisterAndAuthorizeAsync();
        var aProductId = await CreateProductAsync(clientA);

        using var clientB = _factory.CreateClient();
        await clientB.RegisterAndAuthorizeAsync();

        var dto = new { ProductId = aProductId, RuleType = (int)RuleType.TargetPrice, Value = 100m };
        var attempt = await clientB.PostAsJsonAsync("/api/rules", dto);

        attempt.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Get_rules_for_another_users_product_returns_NotFound()
    {
        using var clientA = _factory.CreateClient();
        await clientA.RegisterAndAuthorizeAsync();
        var aProductId = await CreateProductAsync(clientA);
        await CreateRuleAsync(clientA, aProductId, RuleType.TargetPrice, 100m);

        using var clientB = _factory.CreateClient();
        await clientB.RegisterAndAuthorizeAsync();

        var attempt = await clientB.GetAsync($"/api/products/{aProductId}/rules");
        attempt.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    // ---------- helpers ----------

    private static async Task<Guid> CreateProductAsync(HttpClient client)
    {
        var resp = await client.PostAsJsonAsync("/api/products", new AddProductDto
        {
            ProductUrl = $"https://www.trendyol.com/p-{Guid.NewGuid():N}",
            ProductName = "Test ürün",
            Platform = PlatformType.Trendyol
        });
        resp.EnsureSuccessStatusCode();
        return await resp.Content.ReadFromJsonAsync<Guid>();
    }

    private static async Task<Guid> CreateRuleAsync(HttpClient client, Guid productId, RuleType type, decimal value)
    {
        var resp = await client.PostAsJsonAsync("/api/rules",
            new { ProductId = productId, RuleType = (int)type, Value = value });
        resp.EnsureSuccessStatusCode();
        var body = await resp.Content.ReadFromJsonAsync<RuleResponse>();
        return body!.Id;
    }

    private record RuleResponse(Guid Id, Guid ProductId, RuleType RuleType, decimal Value, bool IsActive);
}
