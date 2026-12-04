using Microsoft.EntityFrameworkCore;
using MyWorkItemApi.Data.Configurations;
using MyWorkItemApi.Entities;

namespace MyWorkItemApi.Data;

public sealed class WorkItemsDbContext(DbContextOptions<WorkItemsDbContext> options)
    : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<WorkItem> WorkItems => Set<WorkItem>();
    public DbSet<UserConfirmWorkItem> UserConfirmWorkItems => Set<UserConfirmWorkItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new UserConfiguration());

        var items = modelBuilder.Entity<WorkItem>();
        items.Property(item => item.Title).HasMaxLength(200);
        items.HasIndex(item => new { item.CreatedAt, item.Id }).IsDescending();

        var confirmations = modelBuilder.Entity<UserConfirmWorkItem>();
        confirmations.HasIndex(confirmation => new { confirmation.UserId, confirmation.WorkItemId });
        confirmations.HasIndex(confirmation => confirmation.WorkItemId);
        confirmations.HasOne<User>().WithMany().HasForeignKey(confirmation => confirmation.UserId)
            .OnDelete(DeleteBehavior.NoAction);
        confirmations.HasOne<WorkItem>().WithMany().HasForeignKey(confirmation => confirmation.WorkItemId)
            .OnDelete(DeleteBehavior.NoAction);
    }
}
