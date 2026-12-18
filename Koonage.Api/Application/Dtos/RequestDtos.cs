using Koonage.Api.Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace Koonage.Api.Application.Dtos;

public sealed class CreateRequest
{
    [Required, StringLength(200, MinimumLength = 3)] public string Title { get; init; } = string.Empty;
    [Required, StringLength(4000, MinimumLength = 5)] public string Description { get; init; } = string.Empty;
    [Required, StringLength(100, MinimumLength = 2)] public string Category { get; init; } = string.Empty;
    [EnumDataType(typeof(RequestPriority))] public RequestPriority Priority { get; init; }
}
public sealed class UpdateStatusRequest
{
    [EnumDataType(typeof(RequestStatus))] public RequestStatus Status { get; init; }
    [StringLength(1000)] public string? Comment { get; init; }
}
public sealed class AssignRequest
{
    [Required] public Guid SupportAdminId { get; init; }
}
public sealed record PagedResponse<T>(IReadOnlyList<T> Items, int Page, int PageSize, int TotalCount);
public sealed record RequestResponse(
    Guid Id,
    string Title,
    string Description,
    string Category,
    RequestPriority Priority,
    RequestStatus Status,
    string CustomerEmail,
    string? AssignedSupportAdminEmail,
    DateTime CreatedAtUtc,
    DateTime? ResolvedAtUtc,
    bool IsDeleted);
public sealed record RequestLogResponse(
    Guid Id,
    string Action,
    RequestStatus? PreviousStatus,
    RequestStatus? NewStatus,
    string PerformedByEmail,
    string? AssignedToEmail,
    string? Comment,
    DateTime CreatedAtUtc);
public sealed record DashboardResponse(int Total, int Submitted, int Assigned, int InProgress, int Resolved, int Closed);
