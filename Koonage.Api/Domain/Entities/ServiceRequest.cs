using Koonage.Api.Domain.Enums;

namespace Koonage.Api.Domain.Entities;

public sealed class ServiceRequest : Entity
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public RequestPriority Priority { get; set; }
    public RequestStatus Status { get; set; } = RequestStatus.Submitted;
    public Guid CustomerId { get; set; }
    public User Customer { get; set; } = null!;
    public Guid? AssignedSupportAdminId { get; set; }
    public User? AssignedSupportAdmin { get; set; }
    public DateTime? ResolvedAtUtc { get; set; }
    public ICollection<RequestLog> Logs { get; set; } = [];
}
