using System.Net;
using System.Net.Http.Json;
using Business.Dtos;
using Entities.Enums;
using FiyatDedektifi.Tests.Integration.Infrastructure;
using FluentAssertions;

namespace FiyatDedektifi.Tests.Integration.Products;

[Collection("postgres")]
public class ProductsApiTests : IAsyncLifetime
{
    private readonly DatabaseFixture _db;
    private ApiFactory _factory = null!;

    public ProductsApiTests(DatabaseFixture db) => _db = db;

    public Task InitializeAsync()
    {
        _factory = new ApiFactory(_db.ConnectionString);
        return Task.CompletedTask;
    }

    public Task DisposeAsync() { _factory.Dispose(); return Task.CompletedTask; }

    [Fact]
    public async Task Get_without_token_returns_Unauthorized()
    {
        using var client = _factory.CreateClient();

        var response = await client.GetAsync("/api/products");

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Add_then_Get_returns_product_in_list()
    {
        using var client = _factory.CreateClient();
        await client.RegisterAndAuthorizeAsync();

        var addDto = new AddProductDto
        {
            ProductUrl = "https://www.trendyol.com/test-1",
            ProductName = "Test Ürün 1",
            Platform = PlatformType.Trendyol
        };
        var addResp = await client.PostAsJsonAsync("/api/products", addDto);
        addResp.StatusCode.Should().Be(HttpStatusCode.Created);

        var list = await client.GetFromJsonAsync<List<ProductListDto>>("/api/products");
        list.Should().NotBeNull();
        list!.Should().ContainSingle(p => p.ProductUrl == addDto.ProductUrl && p.ProductName == addDto.ProductName);
    }

    [Fact]
    public async Task User_cannot_access_another_users_product()
    {
        // Kullanıcı A ürün ekler
        using var clientA = _factory.CreateClient();
        await clientA.RegisterAndAuthorizeAsync();
        var addResp = await clientA.PostAsJsonAsync("/api/products", new AddProductDto
        {
            ProductUrl = "https://www.trendyol.com/secret",
            ProductName = "A'nın ürünü",
            Platform = PlatformType.Trendyol
        });
        var productId = await addResp.Content.ReadFromJsonAsync<Guid>();

        // Kullanıcı B aynı ID ile erişmeye çalışır
        using var clientB = _factory.CreateClient();
        await clientB.RegisterAndAuthorizeAsync();

        var attemptGet = await clientB.GetAsync($"/api/products/{productId}");
        attemptGet.StatusCode.Should().Be(HttpStatusCode.NotFound);

        var attemptDelete = await clientB.DeleteAsync($"/api/products/{productId}");
        attemptDelete.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Delete_removes_product()
    {
        using var client = _factory.CreateClient();
        await client.RegisterAndAuthorizeAsync();

        var addResp = await client.PostAsJsonAsync("/api/products", new AddProductDto
        {
            ProductUrl = "https://www.trendyol.com/will-be-deleted",
            ProductName = "Silinecek",
            Platform = PlatformType.Trendyol
        });
        var productId = await addResp.Content.ReadFromJsonAsync<Guid>();

        var del = await client.DeleteAsync($"/api/products/{productId}");
        del.StatusCode.Should().Be(HttpStatusCode.NoContent);

        var get = await client.GetAsync($"/api/products/{productId}");
        get.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task ToggleStatus_flips_IsActive_flag()
    {
        using var client = _factory.CreateClient();
        await client.RegisterAndAuthorizeAsync();

        var addResp = await client.PostAsJsonAsync("/api/products", new AddProductDto
        {
            ProductUrl = "https://www.trendyol.com/toggle",
            ProductName = "Toggle ürünü",
            Platform = PlatformType.Trendyol
        });
        var productId = await addResp.Content.ReadFromJsonAsync<Guid>();

        // Başlangıçta IsActive = true (controller'da öyle set ediliyor)
        var firstToggle = await client.PatchAsync($"/api/products/{productId}/status", null);
        firstToggle.StatusCode.Should().Be(HttpStatusCode.OK);

        var detailAfterFirst = await client.GetFromJsonAsync<ProductDetailDto>($"/api/products/{productId}");
        detailAfterFirst!.IsActive.Should().BeFalse();

        var secondToggle = await client.PatchAsync($"/api/products/{productId}/status", null);
        secondToggle.StatusCode.Should().Be(HttpStatusCode.OK);

        var detailAfterSecond = await client.GetFromJsonAsync<ProductDetailDto>($"/api/products/{productId}");
        detailAfterSecond!.IsActive.Should().BeTrue();
    }
}
