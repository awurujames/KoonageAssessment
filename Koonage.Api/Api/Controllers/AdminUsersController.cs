using Koonage.Api.Application.Dtos;
using Koonage.Api.Application.Services;
using Koonage.Api.Domain.Constants;
using Koonage.Api.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Koonage.Api.Api.Controllers;

[ApiController]
[Authorize(Roles = UserRoles.Admin)]
[Route("api/admin/users")]
public sealed class AdminUsersController(AuthService authService) : ControllerBase
{
    [HttpPost("support-admin")]
    public async Task<ActionResult<AuthResponse>> CreateSupportAdmin(CreateSupportAdminRequest request, CancellationToken cancellationToken) =>
        Ok(await authService.CreateSupportAdminAsync(request, cancellationToken));
}
