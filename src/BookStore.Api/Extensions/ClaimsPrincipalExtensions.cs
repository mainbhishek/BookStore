using System.Security.Claims;
namespace BookStore.Api.Extensions;
public static class ClaimsPrincipalExtensions
{
    public static Guid GetUserId(this ClaimsPrincipal user)
    {
        var raw = user.FindFirstValue(ClaimTypes.NameIdentifier) ?? user.FindFirstValue("sub");
        if (!Guid.TryParse(raw, out var id)) throw new UnauthorizedAccessException("Authenticated user id is missing.");
        return id;
    }
}