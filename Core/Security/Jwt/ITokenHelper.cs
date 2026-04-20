namespace Core.Security.Jwt;

public interface ITokenHelper
{
    AccessToken CreateToken(Guid userId, string email);
}
