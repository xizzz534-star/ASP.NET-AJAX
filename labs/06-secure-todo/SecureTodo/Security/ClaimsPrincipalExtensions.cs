using System.Security.Claims;

namespace SecureTodo.Security;

public static class UserClaimsExtensions
{
    /// <summary>
    /// Id пользователя: из cookie-принципала (NameIdentifier) или из JWT (claim "sub").
    /// </summary>
    public static string? GetUserId(this ClaimsPrincipal user)
        => user.FindFirstValue(ClaimTypes.NameIdentifier) ?? user.FindFirstValue("sub");
}
