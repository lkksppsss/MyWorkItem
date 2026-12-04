using System.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using MyWorkItemApi.Data;
using MyWorkItemApi.Entities;
using MyWorkItemApi.Models.Dtos;
using MyWorkItemApi.Repositories.Interface;

namespace MyWorkItemApi.Repositories;

public sealed class WorkItemRepository(WorkItemsDbContext db) : IWorkItemRepository
{
    public Task<IDbContextTransaction> BeginTransactionAsync(CancellationToken cancellationToken) =>
        db.Database.BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);

    public Task<List<WorkItemListDTO>> ListAsync(
        long userId,
        bool oldestFirst,
        CancellationToken cancellationToken)
    {
        var orderedItems = oldestFirst
            ? db.WorkItems.OrderBy(item => item.CreatedAt).ThenBy(item => item.Id)
            : db.WorkItems.OrderByDescending(item => item.CreatedAt).ThenByDescending(item => item.Id);

        return orderedItems.Select(item => new WorkItemListDTO
        {
            Id = item.Id,
            Title = item.Title,
            CreatedAt = item.CreatedAt,
            IsConfirmed = db.UserConfirmWorkItems.Any(confirmation =>
                confirmation.WorkItemId == item.Id && confirmation.UserId == userId)
        })
            .ToListAsync(cancellationToken);
    }

    public Task<WorkItemDetailDTO?> GetAsync(long id, long userId, CancellationToken cancellationToken) =>
        db.WorkItems.AsNoTracking().Where(item => item.Id == id)
            .Select(item => new WorkItemDetailDTO
            {
                Item = item,
                IsConfirmed = db.UserConfirmWorkItems.Any(confirmation =>
                    confirmation.WorkItemId == item.Id && confirmation.UserId == userId)
            })
            .SingleOrDefaultAsync(cancellationToken);

    public Task<bool> ExistsAsync(long id, CancellationToken cancellationToken) =>
        db.WorkItems.AnyAsync(item => item.Id == id, cancellationToken);

    public Task<List<WorkItemConfirmationDTO>> ListConfirmationStatesAsync(
        long userId, long[] ids, CancellationToken cancellationToken) =>
        db.WorkItems.Where(item => ids.Contains(item.Id))
            .Select(item => new WorkItemConfirmationDTO
            {
                Id = item.Id,
                IsConfirmed = db.UserConfirmWorkItems.Any(confirmation =>
                    confirmation.WorkItemId == item.Id && confirmation.UserId == userId)
            })
            .ToListAsync(cancellationToken);

    public async Task AddConfirmationsAsync(
        IEnumerable<UserConfirmWorkItem> confirmations, CancellationToken cancellationToken)
    {
        db.UserConfirmWorkItems.AddRange(confirmations);
        await db.SaveChangesAsync(cancellationToken);
    }

    public Task<int> RemoveConfirmationAsync(long id, long userId, CancellationToken cancellationToken) =>
        db.UserConfirmWorkItems.Where(confirmation => confirmation.WorkItemId == id && confirmation.UserId == userId)
            .ExecuteDeleteAsync(cancellationToken);

    public async Task AddAsync(WorkItem item, CancellationToken cancellationToken)
    {
        db.WorkItems.Add(item);
        await db.SaveChangesAsync(cancellationToken);
    }

    public Task<int> UpdateAsync(long id, string title, string? description, DateTime updatedAt,
        CancellationToken cancellationToken) =>
        db.WorkItems.Where(item => item.Id == id)
            .ExecuteUpdateAsync(setters => setters
                .SetProperty(item => item.Title, title)
                .SetProperty(item => item.Description, description)
                .SetProperty(item => item.UpdatedAt, updatedAt), cancellationToken);

    public Task<int> RemoveItemConfirmationsAsync(long id, CancellationToken cancellationToken) =>
        db.UserConfirmWorkItems.Where(confirmation => confirmation.WorkItemId == id)
            .ExecuteDeleteAsync(cancellationToken);

    public Task<int> RemoveAsync(long id, CancellationToken cancellationToken) =>
        db.WorkItems.Where(item => item.Id == id).ExecuteDeleteAsync(cancellationToken);
}
