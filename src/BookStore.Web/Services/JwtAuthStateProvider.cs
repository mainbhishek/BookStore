using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.AspNetCore.Components.Authorization;

namespace BookStore.Web.Services;

public sealed class JwtAuthStateProvider : AuthenticationStateProvider
{
    private readonly TokenStore _tokenStore;
    private readonly CartBadgeState _cartBadge;
    private readonly ClaimsPrincipal _anonymous = new(new ClaimsIdentity());

    public JwtAuthStateProvider(TokenStore tokenStore, CartBadgeState cartBadge)
    {
        _tokenStore = tokenStore;
        _cartBadge = cartBadge;
    }

    public override async Task<AuthenticationState> GetAuthenticationStateAsync()
    {
        var token = await _tokenStore.GetTokenAsync();
        if (string.IsNullOrWhiteSpace(token)) return new AuthenticationState(_anonymous);
        return new AuthenticationState(CreatePrincipal(token));
    }

    public async Task SignInAsync(string token, UserProfile profile)
    {
        await _tokenStore.SaveAsync(token, profile);
        NotifyAuthenticationStateChanged(Task.FromResult(new AuthenticationState(CreatePrincipal(token))));
    }

    public async Task SignOutAsync()
    {
        await _tokenStore.ClearAsync();
        _cartBadge.Clear();
        NotifyAuthenticationStateChanged(Task.FromResult(new AuthenticationState(_anonymous)));
    }

    private static ClaimsPrincipal CreatePrincipal(string token)
    {
        var jwt = new JwtSecurityTokenHandler().ReadJwtToken(token);
        var claims = jwt.Claims.Select(NormalizeClaim).ToList();
        var identity = new ClaimsIdentity(claims, authenticationType: "BookStore",
            nameType: ClaimTypes.Name, roleType: ClaimTypes.Role);
        return new ClaimsPrincipal(identity);
    }

    private static Claim NormalizeClaim(Claim claim)
    {
        return claim.Type switch
        {
            "role" or "roles" => new Claim(ClaimTypes.Role, claim.Value),
            "unique_name" or "name" => new Claim(ClaimTypes.Name, claim.Value),
            "sub" => new Claim(ClaimTypes.NameIdentifier, claim.Value),
            "email" => new Claim(ClaimTypes.Email, claim.Value),
            _ => claim
        };
    }
}
