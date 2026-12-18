using BookStore.Application.Auth;
using BookStore.Application.Common.Exceptions;
using BookStore.Application.Common.Interfaces;
using BookStore.Domain.Entities;
using FluentAssertions;
using Moq;
namespace BookStore.UnitTests;
public class AuthServiceTests
{
    private readonly Mock<IUserRepository> _users = new();
    private readonly Mock<IPasswordHasher> _hasher = new();
    private readonly Mock<IJwtTokenService> _jwt = new();
    private readonly AuthService _sut;
    public AuthServiceTests() => _sut = new AuthService(_users.Object, _hasher.Object, _jwt.Object);

    [Fact]
    public async Task Register_WhenEmailExists_ThrowsConflict()
    {
        _users.Setup(x => x.EmailExistsAsync("a@b.com", It.IsAny<CancellationToken>())).ReturnsAsync(true);
        var act = async () => await _sut.RegisterAsync(new RegisterRequest { Email = "a@b.com", Password = "Password1", DisplayName = "A" });
        await act.Should().ThrowAsync<ConflictException>();
    }

    [Fact]
    public async Task Login_WhenValid_ReturnsToken()
    {
        var user = new User { Id = Guid.NewGuid(), Email = "a@b.com", PasswordHash = "h", DisplayName = "A", Role = Roles.Customer };
        _users.Setup(x => x.GetByEmailAsync("a@b.com", It.IsAny<CancellationToken>())).ReturnsAsync(user);
        _hasher.Setup(x => x.Verify("Password1", "h")).Returns(true);
        _jwt.Setup(x => x.CreateToken(user)).Returns("token");
        var result = await _sut.LoginAsync(new LoginRequest { Email = "a@b.com", Password = "Password1" });
        result.AccessToken.Should().Be("token");
        result.Role.Should().Be(Roles.Customer);
    }
}