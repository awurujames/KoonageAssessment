using Koonage.Api.Domain;
using Koonage.Api.Domain.Enums;

namespace Koonage.Api.Tests;

public sealed class RequestStatusRulesTests
{
    [Theory]
    [InlineData(RequestStatus.Submitted, RequestStatus.Assigned)]
    [InlineData(RequestStatus.Assigned, RequestStatus.InProgress)]
    [InlineData(RequestStatus.InProgress, RequestStatus.Resolved)]
    [InlineData(RequestStatus.Resolved, RequestStatus.Closed)]
    public void Allows_valid_status_transitions(RequestStatus current, RequestStatus next) =>
        Assert.True(RequestStatusRules.CanChange(current, next));

    [Theory]
    [InlineData(RequestStatus.Submitted, RequestStatus.Resolved)]
    [InlineData(RequestStatus.Closed, RequestStatus.InProgress)]
    [InlineData(RequestStatus.InProgress, RequestStatus.Submitted)]
    public void Rejects_invalid_status_transitions(RequestStatus current, RequestStatus next) =>
        Assert.False(RequestStatusRules.CanChange(current, next));
}
