using Business.Abstracts;
using Business.Concretes;
using Business.Dtos;
using Core.Security.Jwt;
using Entities.Concretes;
using FluentAssertions;
using Moq;

namespace FiyatDedektifi.Tests.Unit.Auth;

public class AuthManagerTests
{
    private readonly Mock<IUserService> _userService = new();
    private readonly Mock<ITokenHelper> _tokenHelper = new();
    private readonly AuthManager _sut;

    public AuthManagerTests()
    {
        _sut = new AuthManager(_userService.Object, _tokenHelper.Object);
    }

    // ---------- Register ----------

    [Fact]
    public async Task RegisterAsync_throws_when_email_already_exists()
    {
        var dto = new UserForRegisterDto { Email = "ali@x.com", Password = "secret123" };
        _userService.Setup(s => s.GetByEmailAsync(dto.Email))
            .ReturnsAsync(new User { Email = dto.Email });

        var act = () => _sut.RegisterAsync(dto);

        await act.Should().ThrowAsync<Exception>()
            .WithMessage("*kullanılıyor*");
        _userService.Verify(s => s.AddAsync(It.IsAny<User>()), Times.Never);
    }

    [Fact]
    public async Task RegisterAsync_creates_user_with_hashed_password_when_email_is_unique()
    {
        var dto = new UserForRegisterDto { Email = "new@x.com", Password = "Pa$$w0rd" };
        _userService.Setup(s => s.GetByEmailAsync(dto.Email)).ReturnsAsync((User?)null);

        User? captured = null;
        _userService.Setup(s => s.AddAsync(It.IsAny<User>()))
            .Callback<User>(u => captured = u)
            .Returns(Task.CompletedTask);

        var result = await _sut.RegisterAsync(dto);

        captured.Should().NotBeNull();
        captured!.Email.Should().Be(dto.Email);
        captured.Id.Should().NotBe(Guid.Empty);
        captured.PasswordHash.Should().NotBe(dto.Password); // düz metin saklanmamalı
        BCrypt.Net.BCrypt.Verify(dto.Password, captured.PasswordHash).Should().BeTrue();
        captured.CreatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));

        result.Should().BeSameAs(captured);
    }

    // ---------- Login ----------

    [Fact]
    public async Task LoginAsync_throws_when_user_not_found()
    {
        _userService.Setup(s => s.GetByEmailAsync(It.IsAny<string>()))
            .ReturnsAsync((User?)null);

        var act = () => _sut.LoginAsync(new UserForLoginDto { Email = "x@x.com", Password = "any" });

        await act.Should().ThrowAsync<Exception>()
            .WithMessage("*bulunamadı*");
    }

    [Fact]
    public async Task LoginAsync_throws_when_password_does_not_match()
    {
        var hash = BCrypt.Net.BCrypt.HashPassword("correct-password");
        _userService.Setup(s => s.GetByEmailAsync("ali@x.com"))
            .ReturnsAsync(new User { Email = "ali@x.com", PasswordHash = hash });

        var act = () => _sut.LoginAsync(new UserForLoginDto { Email = "ali@x.com", Password = "wrong-password" });

        await act.Should().ThrowAsync<Exception>()
            .WithMessage("*Parola*");
    }

    [Fact]
    public async Task LoginAsync_returns_user_when_credentials_are_correct()
    {
        var password = "correct-password";
        var existing = new User
        {
            Id = Guid.NewGuid(),
            Email = "ali@x.com",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(password)
        };
        _userService.Setup(s => s.GetByEmailAsync(existing.Email))
            .ReturnsAsync(existing);

        var result = await _sut.LoginAsync(new UserForLoginDto { Email = existing.Email, Password = password });

        result.Should().BeSameAs(existing);
    }

    // ---------- CreateAccessToken ----------

    [Fact]
    public void CreateAccessToken_delegates_to_TokenHelper()
    {
        var user = new User { Id = Guid.NewGuid(), Email = "ali@x.com" };
        var expectedToken = new AccessToken { Token = "jwt.token.here", Expiration = DateTime.UtcNow.AddHours(1) };
        _tokenHelper.Setup(t => t.CreateToken(user.Id, user.Email)).Returns(expectedToken);

        var result = _sut.CreateAccessToken(user);

        result.Should().BeSameAs(expectedToken);
        _tokenHelper.Verify(t => t.CreateToken(user.Id, user.Email), Times.Once);
    }
}
