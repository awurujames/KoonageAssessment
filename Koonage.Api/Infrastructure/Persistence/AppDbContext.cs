using Koonage.Api.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Koonage.Api.Infrastructure.Persistence;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<ServiceRequest> ServiceRequests => Set<ServiceRequest>();
    public DbSet<RequestLog> RequestLogs => Set<RequestLog>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.HasIndex(x => x.Email).IsUnique();
            entity.Property(x => x.Email).HasMaxLength(320).IsRequired();
            entity.Property(x => x.FullName).HasMaxLength(150).IsRequired();
            entity.Property(x => x.PasswordHash).IsRequired();
            entity.Property(x => x.Role).HasConversion<string>();
            entity.HasQueryFilter(x => !x.IsDeleted);
        });

        modelBuilder.Entity<ServiceRequest>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Title).HasMaxLength(200).IsRequired();
            entity.Property(x => x.Description).HasMaxLength(4000).IsRequired();
            entity.Property(x => x.Category).HasMaxLength(100).IsRequired();
            entity.Property(x => x.Priority).HasConversion<string>();
            entity.Property(x => x.Status).HasConversion<string>();
            entity.HasOne(x => x.Customer).WithMany().HasForeignKey(x => x.CustomerId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(x => x.AssignedSupportAdmin).WithMany().HasForeignKey(x => x.AssignedSupportAdminId).OnDelete(DeleteBehavior.Restrict);
            entity.HasIndex(x => new { x.Status, x.Priority });
            entity.HasIndex(x => x.CustomerId);
            entity.HasIndex(x => x.AssignedSupportAdminId);
            entity.HasQueryFilter(x => !x.IsDeleted);
        });

        modelBuilder.Entity<RequestLog>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Action).HasMaxLength(50).IsRequired();
            entity.Property(x => x.PerformedByEmail).HasMaxLength(320).IsRequired();
            entity.Property(x => x.AssignedToEmail).HasMaxLength(320);
            entity.Property(x => x.PreviousStatus).HasConversion<string>();
            entity.Property(x => x.NewStatus).HasConversion<string>();
            entity.HasOne(x => x.ServiceRequest).WithMany(x => x.Logs).HasForeignKey(x => x.ServiceRequestId);
            entity.HasIndex(x => x.ServiceRequestId);
            entity.HasQueryFilter(x => !x.IsDeleted);
        });
    }
}
