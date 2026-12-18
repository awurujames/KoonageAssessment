using Koonage.Api.Application.Dtos;
using Koonage.Api.Application.Services;
using Koonage.Api.Domain.Constants;
using Koonage.Api.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Koonage.Api.Api.Controllers;

[ApiController]
[Authorize(Roles = UserRoles.SupportAdmin)]
[Route("api/support/requests")]
public sealed class SupportRequestsController(RequestService requestService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<PagedResponse<RequestResponse>>> Get([FromQuery] string? search, [FromQuery] RequestStatus? status, [FromQuery] RequestPriority? priority, [FromQuery] int page = 1, [FromQuery] int pageSize = 20, CancellationToken cancellationToken = default) =>
        Ok(await requestService.GetVisibleAsync(search, status, priority, page, pageSize, cancellationToken));

    [HttpPut("{id:guid}/status")]
    public async Task<IActionResult> UpdateStatus(Guid id, UpdateStatusRequest request, CancellationToken cancellationToken)
    {
        await requestService.UpdateStatusAsync(id, request, cancellationToken);
        return NoContent();
    }
}
