using Koonage.Api.Application.Dtos;
using Koonage.Api.Application.Services;
using Koonage.Api.Domain.Constants;
using Koonage.Api.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Koonage.Api.Api.Controllers;

[ApiController]
[Authorize(Roles = UserRoles.Admin)]
[Route("api/admin/requests")]
public sealed class AdminRequestsController(RequestService requestService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<PagedResponse<RequestResponse>>> Get([FromQuery] string? search, [FromQuery] RequestStatus? status, [FromQuery] RequestPriority? priority, [FromQuery] int page = 1, [FromQuery] int pageSize = 20, CancellationToken cancellationToken = default) =>
        Ok(await requestService.GetVisibleAsync(search, status, priority, page, pageSize, cancellationToken));

    [HttpPut("{id:guid}/assignment")]
    public async Task<IActionResult> Assign(Guid id, AssignRequest request, CancellationToken cancellationToken)
    {
        await requestService.AssignAsync(id, request.SupportAdminId, cancellationToken);
        return NoContent();
    }

    [HttpPut("{id:guid}/status")]
    public async Task<IActionResult> UpdateStatus(Guid id, UpdateStatusRequest request, CancellationToken cancellationToken)
    {
        await requestService.UpdateStatusAsync(id, request, cancellationToken);
        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        await requestService.SoftDeleteAsync(id, cancellationToken);
        return NoContent();
    }

    [HttpPost("{id:guid}/restore")]
    public async Task<IActionResult> Restore(Guid id, CancellationToken cancellationToken)
    {
        await requestService.RestoreAsync(id, cancellationToken);
        return NoContent();
    }
}
