using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;

namespace BookStore.Web.Services;

public sealed class TokenStore
{
    private const string TokenKey = "bs.access_token";
    private const string ProfileKey = "bs.profile";
    private readonly ProtectedSessionStorage _storage;
    private string? _accessToken;

    public TokenStore(ProtectedSessionStorage storage) => _storage = storage;

    public async Task SaveAsync(string token, UserProfile profile)
    {
        _accessToken = token;
        await _storage.SetAsync(TokenKey, token);
        await _storage.SetAsync(ProfileKey, profile);
    }

    public async Task<string?> GetTokenAsync()
    {
        if (!string.IsNullOrWhiteSpace(_accessToken)) return _accessToken;
        try
        {
            var result = await _storage.GetAsync<string>(TokenKey);
            if (result.Success && !string.IsNullOrWhiteSpace(result.Value))
            {
                _accessToken = result.Value;
                return _accessToken;
            }
        }
        catch { }
        return null;
    }

    public async Task ClearAsync()
    {
        _accessToken = null;
        await _storage.DeleteAsync(TokenKey);
        await _storage.DeleteAsync(ProfileKey);
    }
}

public sealed class UserProfile
{
    public Guid UserId { get; set; }
    public string Email { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public string Role { get; set; } = "Customer";
}