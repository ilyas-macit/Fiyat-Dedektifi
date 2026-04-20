namespace Core.Security.Jwt;

public class AccessToken
{
    public string Token { get; set; } = null!;
    public DateTime Expiration { get; set; }
}
