using Business.Dtos;
using Core.Security.Jwt;
using Entities.Concretes;

namespace Business.Abstracts;

public interface IAuthService
{
    Task<User> RegisterAsync(UserForRegisterDto userForRegisterDto);
    Task<User> LoginAsync(UserForLoginDto userForLoginDto);
    AccessToken CreateAccessToken(User user);
}
