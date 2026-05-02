using System.Net;
using System.Net.Http.Json;
using Business.Dtos;
using Core.Security.Jwt;
using FiyatDedektifi.Tests.Integration.Infrastructure;
using FluentAssertions;

namespace FiyatDedektifi.Tests.Integration.Auth;

[Collection("postgres")]
public class AuthApiTests : IAsyncLifetime
{
    private readonly DatabaseFixture _db;
    private ApiFactory _factory = null!;
    private HttpClient _client = null!;

    public AuthApiTests(DatabaseFixture db) => _db = db;

    public Task InitializeAsync()
    {
        _factory = new ApiFactory(_db.ConnectionString);
        _client = _factory.CreateClient();
        return Task.CompletedTask;
    }

    public Task DisposeAsync()
    {
        _client.Dispose();
        _factory.Dispose();
        return Task.CompletedTask;
    }

    [Fact]
    public async Task Register_then_login_then_me_works_end_to_end()
    {
        var email = UniqueEmail();
        var password = "Pa$$w0rd1";

        // Register
        var register = await _client.PostAsJsonAsync("/api/auth/register",
            new UserForRegisterDto { Email = email, Password = password });
        register.StatusCode.Should().Be(HttpStatusCode.OK);

        // Login (Register'dan dönen token yerine ayrıca login akışını da doğrula)
        var login = await _client.PostAsJsonAsync("/api/auth/login",
            new UserForLoginDto { Email = email, Password = password });
        login.StatusCode.Should().Be(HttpStatusCode.OK);

        var token = await login.Content.ReadFromJsonAsync<AccessToken>();
        token.Should().NotBeNull();
        token!.Token.Should().NotBeNullOrWhiteSpace();
        token.Expiration.Should().BeAfter(DateTime.UtcNow);

        // /me — Authorize attribute'unu doğrular
        _client.DefaultRequestHeaders.Authorization =
            new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token.Token);

        var me = await _client.GetAsync("/api/auth/me");
        me.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task Register_with_duplicate_email_returns_BadRequest()
    {
        var email = UniqueEmail();
        var dto = new UserForRegisterDto { Email = email, Password = "Pa$$w0rd1" };

        var first = await _client.PostAsJsonAsync("/api/auth/register", dto);
        first.StatusCode.Should().Be(HttpStatusCode.OK);

        var second = await _client.PostAsJsonAsync("/api/auth/register", dto);
        second.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task Login_with_wrong_password_returns_BadRequest()
    {
        var email = UniqueEmail();
        await _client.PostAsJsonAsync("/api/auth/register",
            new UserForRegisterDto { Email = email, Password = "Correct1!" });

        var login = await _client.PostAsJsonAsync("/api/auth/login",
            new UserForLoginDto { Email = email, Password = "Wrong1!" });

        login.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task Me_without_token_returns_Unauthorized()
    {
        var response = await _client.GetAsync("/api/auth/me");

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    private static string UniqueEmail() => $"u_{Guid.NewGuid():N}@test.com";
}
