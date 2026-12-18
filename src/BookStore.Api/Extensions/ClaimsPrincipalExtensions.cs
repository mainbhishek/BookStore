using System.Security.Claims;
using BookStore.Application.Common.Exceptions;

namespace BookStore.Api.Extensions;

public static class ClaimsPrincipalExtensions
{
    public static Guid GetUserId(this ClaimsPrincipal user)
    {
        var raw = user.FindFirstValue(ClaimTypes.NameIdentifier) ?? user.FindFirstValue("sub");
        if (!Guid.TryParse(raw, out var id))
        {
            throw new UnauthorizedAppException("Authenticated user id is missing.");
        }

        return id;
    }

    public static string GetRole(this ClaimsPrincipal user)
    {
        var role = user.FindFirstValue(ClaimTypes.Role);
        if (string.IsNullOrWhiteSpace(role))
        {
            throw new UnauthorizedAppException("Authenticated user role is missing.");
        }

        return role;
    }
}