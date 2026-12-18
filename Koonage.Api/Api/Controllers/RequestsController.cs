using Koonage.Api.Application.Dtos;
using Koonage.Api.Application.Services;
using Koonage.Api.Domain.Constants;
using Koonage.Api.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Koonage.Api.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/requests")]
public sealed class RequestsController(RequestService requestService) : ControllerBase
{
    [HttpPost]
    [Authorize(Roles = UserRoles.Customer)]
    public async Task<ActionResult<RequestResponse>> Create(CreateRequest request, CancellationToken cancellationToken) =>
        Created(string.Empty, await requestService.CreateAsync(request, cancellationToken));

    [HttpGet]
    public async Task<ActionResult<PagedResponse<RequestResponse>>> Get([FromQuery] string? search, [FromQuery] RequestStatus? status, [FromQuery] RequestPriority? priority, [FromQuery] int page = 1, [FromQuery] int pageSize = 20, CancellationToken cancellationToken = default) =>
        Ok(await requestService.GetVisibleAsync(search, status, priority, page, pageSize, cancellationToken));

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<RequestResponse>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var request = await requestService.GetAsync(id, cancellationToken);
        return request is null ? NotFound() : Ok(request);
    }

    [HttpGet("{id:guid}/logs")]
    public async Task<ActionResult<IReadOnlyList<RequestLogResponse>>> GetLogs(Guid id, CancellationToken cancellationToken)
    {
        var logs = await requestService.GetLogsAsync(id, cancellationToken);
        return logs is null ? NotFound() : Ok(logs);
    }
}
