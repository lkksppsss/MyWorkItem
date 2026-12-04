using MyWorkItemApi.Entities;
using MyWorkItemApi.Models.ViewModels;
using MyWorkItemApi.Repositories.Interface;

namespace MyWorkItemApi.Services;

public sealed class WorkItemService(IWorkItemRepository workItems)
{
    private static readonly TimeZoneInfo Taipei = TimeZoneInfo.FindSystemTimeZoneById("Asia/Taipei");

    public async Task<List<WorkItemListItemViewModel>> ListAsync(
        long userId, bool oldestFirst, CancellationToken cancellationToken)
    {
        var items = await workItems.ListAsync(userId, oldestFirst, cancellationToken);
        return items.ConvertAll(item => new WorkItemListItemViewModel
        {
            Id = item.Id,
            Title = item.Title,
            CreatedAt = item.CreatedAt,
            IsConfirmed = item.IsConfirmed
        });
    }

    public async Task<WorkItemDetailViewModel?> GetAsync(long id, long userId, CancellationToken cancellationToken)
    {
        var detail = await workItems.GetAsync(id, userId, cancellationToken);
        return detail is null ? null : ToDetailViewModel(detail.Item, detail.IsConfirmed);
    }

    public async Task<bool> ConfirmBatchAsync(long userId, long[] requestedIds, CancellationToken cancellationToken)
    {
        var ids = requestedIds.Distinct().ToArray();
        await using var transaction = await workItems.BeginTransactionAsync(cancellationToken);
        var items = await workItems.ListConfirmationStatesAsync(userId, ids, cancellationToken);
        if (items.Count != ids.Length)
        {
            return false;
        }

        var now = TaipeiNow();
        var confirmations = items.Where(item => !item.IsConfirmed).Select(item => new UserConfirmWorkItem
        {
            UserId = userId,
            WorkItemId = item.Id,
            ConfirmedAt = now
        }).ToArray();
        if (confirmations.Length > 0)
        {
            await workItems.AddConfirmationsAsync(confirmations, cancellationToken);
        }

        await transaction.CommitAsync(cancellationToken);
        return true;
    }

    public async Task<bool> RevokeConfirmationAsync(long id, long userId, CancellationToken cancellationToken)
    {
        if (!await workItems.ExistsAsync(id, cancellationToken))
        {
            return false;
        }

        await workItems.RemoveConfirmationAsync(id, userId, cancellationToken);
        return true;
    }

    public async Task<WorkItemDetailViewModel> CreateAsync(string title, string? description,
        CancellationToken cancellationToken)
    {
        var now = TaipeiNow();
        var item = new WorkItem { Title = title.Trim(), Description = description, CreatedAt = now, UpdatedAt = now };
        await workItems.AddAsync(item, cancellationToken);
        return ToDetailViewModel(item, isConfirmed: false);
    }

    public async Task<bool> UpdateAsync(long id, string title, string? description, CancellationToken cancellationToken) =>
        await workItems.UpdateAsync(id, title.Trim(), description, TaipeiNow(), cancellationToken) != 0;

    public async Task<bool> DeleteAsync(long id, CancellationToken cancellationToken)
    {
        await using var transaction = await workItems.BeginTransactionAsync(cancellationToken);
        if (!await workItems.ExistsAsync(id, cancellationToken))
        {
            return false;
        }

        await workItems.RemoveItemConfirmationsAsync(id, cancellationToken);
        await workItems.RemoveAsync(id, cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        return true;
    }

    private static WorkItemDetailViewModel ToDetailViewModel(WorkItem item, bool isConfirmed) =>
        new()
        {
            Id = item.Id,
            Title = item.Title,
            Description = item.Description,
            CreatedAt = item.CreatedAt,
            UpdatedAt = item.UpdatedAt,
            IsConfirmed = isConfirmed
        };

    private static DateTime TaipeiNow() => TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, Taipei);
}
