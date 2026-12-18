using BookStore.Application.Common.Exceptions;
using BookStore.Application.Common.Interfaces;
using BookStore.Domain.Entities;
namespace BookStore.Application.Auth;
public interface IAuthService
{
    Task<AuthResponse> RegisterAsync(RegisterRequest request, CancellationToken ct = default);
    Task<AuthResponse> LoginAsync(LoginRequest request, CancellationToken ct = default);
}
public sealed class AuthService : IAuthService
{
    private readonly IUserRepository _users;
    private readonly IPasswordHasher _hasher;
    private readonly IJwtTokenService _jwt;
    public AuthService(IUserRepository users, IPasswordHasher hasher, IJwtTokenService jwt)
    { _users = users; _hasher = hasher; _jwt = jwt; }

    public async Task<AuthResponse> RegisterAsync(RegisterRequest request, CancellationToken ct = default)
    {
        var email = request.Email.Trim().ToLowerInvariant();
        if (await _users.EmailExistsAsync(email, ct)) throw new ConflictException("An account with this email already exists.");
        if (string.IsNullOrEmpty(request.Password) || request.Password.Length < 8 || !request.Password.Any(char.IsLetter) || !request.Password.Any(char.IsDigit))
            throw new ValidationAppException("Password must be at least 8 characters and contain a letter and a number.");
        var user = new User
        {
            Id = Guid.NewGuid(), Email = email, DisplayName = request.DisplayName.Trim(),
            PasswordHash = _hasher.Hash(request.Password), Role = Roles.Customer, CreatedAtUtc = DateTime.UtcNow
        };
        await _users.AddAsync(user, ct); await _users.SaveChangesAsync(ct);
        return Map(user);
    }

    public async Task<AuthResponse> LoginAsync(LoginRequest request, CancellationToken ct = default)
    {
        var email = request.Email.Trim().ToLowerInvariant();
        var user = await _users.GetByEmailAsync(email, ct);
        if (user is null || !_hasher.Verify(request.Password, user.PasswordHash))
            throw new UnauthorizedAppException("Invalid email or password.");
        return Map(user);
    }

    private AuthResponse Map(User user) => new()
    {
        AccessToken = _jwt.CreateToken(user), ExpiresAtUtc = DateTime.UtcNow.AddHours(8),
        UserId = user.Id, Email = user.Email, DisplayName = user.DisplayName, Role = user.Role
    };
}