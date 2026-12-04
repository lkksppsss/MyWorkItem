using Microsoft.EntityFrameworkCore.Storage;
using MyWorkItemApi.Entities;
using MyWorkItemApi.Models.Dtos;

namespace MyWorkItemApi.Repositories.Interface;

public interface IWorkItemRepository
{
    Task<IDbContextTransaction> BeginTransactionAsync(CancellationToken cancellationToken);
    Task<List<WorkItemListDTO>> ListAsync(long userId, bool oldestFirst, CancellationToken cancellationToken);
    Task<WorkItemDetailDTO?> GetAsync(long id, long userId, CancellationToken cancellationToken);
    Task<bool> ExistsAsync(long id, CancellationToken cancellationToken);
    Task<List<WorkItemConfirmationDTO>> ListConfirmationStatesAsync(
        long userId, long[] ids, CancellationToken cancellationToken);
    Task AddConfirmationsAsync(IEnumerable<UserConfirmWorkItem> confirmations, CancellationToken cancellationToken);
    Task<int> RemoveConfirmationAsync(long id, long userId, CancellationToken cancellationToken);
    Task AddAsync(WorkItem item, CancellationToken cancellationToken);
    Task<int> UpdateAsync(long id, string title, string? description, DateTime updatedAt, CancellationToken cancellationToken);
    Task<int> RemoveItemConfirmationsAsync(long id, CancellationToken cancellationToken);
    Task<int> RemoveAsync(long id, CancellationToken cancellationToken);
}
