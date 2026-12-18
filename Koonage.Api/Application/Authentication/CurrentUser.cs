using System.Security.Claims;

namespace Koonage.Api.Application.Authentication;

public sealed class CurrentUser(IHttpContextAccessor httpContextAccessor)
{
    public Guid Id => Guid.TryParse(httpContextAccessor.HttpContext?.User.FindFirstValue(ClaimTypes.NameIdentifier), out var id)
        ? id
        : throw new UnauthorizedAccessException("The authenticated user is invalid.");

    public string Email => httpContextAccessor.HttpContext?.User.FindFirstValue(ClaimTypes.Email)
        ?? throw new UnauthorizedAccessException("The authenticated user email is missing.");

    public string Role => httpContextAccessor.HttpContext?.User.FindFirstValue(ClaimTypes.Role)
        is { Length: > 0 } role
        ? role
        : throw new UnauthorizedAccessException("The authenticated user role is missing.");
}
