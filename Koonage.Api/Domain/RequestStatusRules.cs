using Koonage.Api.Domain.Enums;

namespace Koonage.Api.Domain;

public static class RequestStatusRules
{
    public static bool CanChange(RequestStatus current, RequestStatus next) => (current, next) switch
    {
        (RequestStatus.Submitted, RequestStatus.Assigned) => true,
        (RequestStatus.Assigned, RequestStatus.InProgress) => true,
        (RequestStatus.InProgress, RequestStatus.Resolved) => true,
        (RequestStatus.Resolved, RequestStatus.Closed) => true,
        _ => false
    };
}
