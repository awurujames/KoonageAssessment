using Koonage.Api.Domain.Enums;

namespace Koonage.Api.Domain.Entities;

public sealed class RequestLog : Entity
{
    public Guid ServiceRequestId { get; set; }
    public ServiceRequest ServiceRequest { get; set; } = null!;
    public string Action { get; set; } = string.Empty;
    public RequestStatus? PreviousStatus { get; set; }
    public RequestStatus? NewStatus { get; set; }
    public string PerformedByEmail { get; set; } = string.Empty;
    public string? AssignedToEmail { get; set; }
    public string? Comment { get; set; }
}
