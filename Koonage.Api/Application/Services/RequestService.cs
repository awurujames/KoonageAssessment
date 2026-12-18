using Koonage.Api.Application.Authentication;
using Koonage.Api.Application.Dtos;
using Koonage.Api.Domain;
using Koonage.Api.Domain.Constants;
using Koonage.Api.Domain.Entities;
using Koonage.Api.Domain.Enums;
using Koonage.Api.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Koonage.Api.Application.Services;

public sealed class RequestService(AppDbContext db, CurrentUser currentUser)
{
    public async Task<RequestResponse> CreateAsync(CreateRequest request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Title) || string.IsNullOrWhiteSpace(request.Description) || string.IsNullOrWhiteSpace(request.Category))
            throw new InvalidOperationException("Title, description, and category are required.");
        var entity = new ServiceRequest
        {
            Title = request.Title.Trim(), Description = request.Description.Trim(), Category = request.Category.Trim(),
            Priority = request.Priority, CustomerId = currentUser.Id
        };
        db.ServiceRequests.Add(entity);
        db.RequestLogs.Add(new RequestLog { ServiceRequestId = entity.Id, Action = "Created", PerformedByEmail = currentUser.Email });
        await db.SaveChangesAsync(cancellationToken);
        return ToResponse(await LoadAsync(entity.Id, cancellationToken));
    }

    public async Task<PagedResponse<RequestResponse>> GetVisibleAsync(string? search, RequestStatus? status, RequestPriority? priority, int page, int pageSize, CancellationToken cancellationToken)
    {
        if (page < 1 || pageSize is < 1 or > 100) throw new InvalidOperationException("Page must be at least 1 and pageSize must be between 1 and 100.");
        var query = VisibleRequests();
        if (IsAdmin()) query = query.IgnoreQueryFilters();
        if (!string.IsNullOrWhiteSpace(search)) query = query.Where(x => x.Title.Contains(search) || x.Description.Contains(search));
        if (status.HasValue) query = query.Where(x => x.Status == status.Value);
        if (priority.HasValue) query = query.Where(x => x.Priority == priority.Value);
        var total = await query.CountAsync(cancellationToken);
        var items = await query.OrderByDescending(x => x.CreatedAtUtc).Skip((page - 1) * pageSize).Take(pageSize).ToListAsync(cancellationToken);
        return new PagedResponse<RequestResponse>(items.Select(ToResponse).ToList(), page, pageSize, total);
    }

    public async Task<RequestResponse?> GetAsync(Guid id, CancellationToken cancellationToken)
    {
        var query = VisibleRequests();
        if (IsAdmin()) query = query.IgnoreQueryFilters();
        var entity = await query.SingleOrDefaultAsync(x => x.Id == id, cancellationToken);
        return entity is null ? null : ToResponse(entity);
    }

    public async Task AssignAsync(Guid id, Guid supportAdminId, CancellationToken cancellationToken)
    {
        var request = await db.ServiceRequests.SingleOrDefaultAsync(x => x.Id == id, cancellationToken) ?? throw new KeyNotFoundException("Request was not found.");
        if (request.AssignedSupportAdminId.HasValue && request.Status == RequestStatus.InProgress)
            throw new InvalidOperationException("An in-progress request cannot be reassigned.");
        var supportAdmin = await db.Users.SingleOrDefaultAsync(x => x.Id == supportAdminId && x.Role == UserRoles.SupportAdmin, cancellationToken)
            ?? throw new InvalidOperationException("The selected user is not an active Support Admin.");
        request.AssignedSupportAdminId = supportAdmin.Id;
        request.Status = RequestStatus.Assigned;
        request.UpdatedAtUtc = DateTime.UtcNow;
        db.RequestLogs.Add(new RequestLog { ServiceRequestId = id, Action = "Assigned", PerformedByEmail = currentUser.Email, AssignedToEmail = supportAdmin.Email });
        await db.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateStatusAsync(Guid id, UpdateStatusRequest update, CancellationToken cancellationToken)
    {
        var request = await db.ServiceRequests.SingleOrDefaultAsync(x => x.Id == id, cancellationToken) ?? throw new KeyNotFoundException("Request was not found.");
        if (!IsAdmin() && request.AssignedSupportAdminId != currentUser.Id) throw new UnauthorizedAccessException("You can only update requests assigned to you.");
        if (!RequestStatusRules.CanChange(request.Status, update.Status)) throw new InvalidOperationException($"Cannot change status from {request.Status} to {update.Status}.");
        var previous = request.Status;
        request.Status = update.Status;
        request.UpdatedAtUtc = DateTime.UtcNow;
        request.ResolvedAtUtc = update.Status == RequestStatus.Resolved ? DateTime.UtcNow : request.ResolvedAtUtc;
        db.RequestLogs.Add(new RequestLog { ServiceRequestId = id, Action = "StatusChanged", PreviousStatus = previous, NewStatus = update.Status, PerformedByEmail = currentUser.Email, Comment = update.Comment });
        await db.SaveChangesAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<RequestLogResponse>?> GetLogsAsync(Guid id, CancellationToken cancellationToken)
    {
        if (await GetAsync(id, cancellationToken) is null) return null;
        var logs = db.RequestLogs.AsQueryable();
        if (IsAdmin()) logs = logs.IgnoreQueryFilters();
        return await logs.Where(x => x.ServiceRequestId == id).OrderByDescending(x => x.CreatedAtUtc)
            .Select(x => new RequestLogResponse(x.Id, x.Action, x.PreviousStatus, x.NewStatus, x.PerformedByEmail, x.AssignedToEmail, x.Comment, x.CreatedAtUtc)).ToListAsync(cancellationToken);
    }

    public async Task SoftDeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        var request = await db.ServiceRequests.IgnoreQueryFilters().SingleOrDefaultAsync(x => x.Id == id, cancellationToken) ?? throw new KeyNotFoundException("Request was not found.");
        request.IsDeleted = true; request.UpdatedAtUtc = DateTime.UtcNow;
        await db.SaveChangesAsync(cancellationToken);
    }

    public async Task RestoreAsync(Guid id, CancellationToken cancellationToken)
    {
        var request = await db.ServiceRequests.IgnoreQueryFilters().SingleOrDefaultAsync(x => x.Id == id, cancellationToken) ?? throw new KeyNotFoundException("Request was not found.");
        request.IsDeleted = false;
        request.UpdatedAtUtc = DateTime.UtcNow;
        await db.SaveChangesAsync(cancellationToken);
    }

    public async Task<DashboardResponse> DashboardAsync(CancellationToken cancellationToken)
    {
        var requests = await VisibleRequests().Select(x => x.Status).ToListAsync(cancellationToken);
        return new DashboardResponse(requests.Count, Count(RequestStatus.Submitted), Count(RequestStatus.Assigned), Count(RequestStatus.InProgress), Count(RequestStatus.Resolved), Count(RequestStatus.Closed));
        int Count(RequestStatus status) => requests.Count(x => x == status);
    }

    private IQueryable<ServiceRequest> VisibleRequests()
    {
        var query = db.ServiceRequests.Include(x => x.Customer).Include(x => x.AssignedSupportAdmin).AsQueryable();
        if (IsAdmin()) return query;
        return currentUser.Role == UserRoles.SupportAdmin
            ? query.Where(x => x.AssignedSupportAdminId == currentUser.Id)
            : query.Where(x => x.CustomerId == currentUser.Id);
    }

    private bool IsAdmin() => currentUser.Role == UserRoles.Admin;

    private async Task<ServiceRequest> LoadAsync(Guid id, CancellationToken cancellationToken) => await db.ServiceRequests.Include(x => x.Customer).Include(x => x.AssignedSupportAdmin).SingleAsync(x => x.Id == id, cancellationToken);
    private static RequestResponse ToResponse(ServiceRequest x) => new(x.Id, x.Title, x.Description, x.Category, x.Priority, x.Status, x.Customer.Email, x.AssignedSupportAdmin?.Email, x.CreatedAtUtc, x.ResolvedAtUtc, x.IsDeleted);
}
