using Business.Abstracts;
using Business.Dtos;
using Core.Security.Jwt;
using Entities.Concretes;
using BCrypt.Net;

namespace Business.Concretes;

public class AuthManager : IAuthService
{
    private readonly IUserService _userService;
    private readonly ITokenHelper _tokenHelper;

    public AuthManager(IUserService userService, ITokenHelper tokenHelper)
    {
        _userService = userService;
        _tokenHelper = tokenHelper;
    }

    public async Task<User> RegisterAsync(UserForRegisterDto userForRegisterDto)
    {
        var existingUser = await _userService.GetByEmailAsync(userForRegisterDto.Email);
        if (existingUser != null)
        {
            throw new Exception("Bu e-posta adresi zaten kullanılıyor.");
        }

        var passwordHash = BCrypt.Net.BCrypt.HashPassword(userForRegisterDto.Password);

        var user = new User
        {
            Id = Guid.NewGuid(),
            Email = userForRegisterDto.Email,
            PasswordHash = passwordHash,
            CreatedAt = DateTime.UtcNow
        };

        await _userService.AddAsync(user);
        return user;
    }

    public async Task<User> LoginAsync(UserForLoginDto userForLoginDto)
    {
        var userToCheck = await _userService.GetByEmailAsync(userForLoginDto.Email);
        if (userToCheck == null)
        {
            throw new Exception("Kullanıcı bulunamadı.");
        }

        if (!BCrypt.Net.BCrypt.Verify(userForLoginDto.Password, userToCheck.PasswordHash))
        {
            throw new Exception("Parola hatalı.");
        }

        return userToCheck;
    }

    public AccessToken CreateAccessToken(User user)
    {
        return _tokenHelper.CreateToken(user.Id, user.Email);
    }
}
