using System.Net.Http.Headers;
using System.Net.Http.Json;
using Business.Dtos;
using Core.Security.Jwt;

namespace FiyatDedektifi.Tests.Integration.Infrastructure;

/// <summary>
/// Test'lerde tekrar eden Register + Login + Bearer akışını sarmalayan helper.
/// </summary>
public static class TestClient
{
    public static async Task<(string Email, string Token)> RegisterAndAuthorizeAsync(this HttpClient client)
    {
        var email = $"u_{Guid.NewGuid():N}@test.com";
        const string password = "Pa$$w0rd1";

        var register = await client.PostAsJsonAsync("/api/auth/register",
            new UserForRegisterDto { Email = email, Password = password });
        register.EnsureSuccessStatusCode();

        var login = await client.PostAsJsonAsync("/api/auth/login",
            new UserForLoginDto { Email = email, Password = password });
        login.EnsureSuccessStatusCode();

        var token = await login.Content.ReadFromJsonAsync<AccessToken>();
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token!.Token);
        return (email, token.Token);
    }
}
