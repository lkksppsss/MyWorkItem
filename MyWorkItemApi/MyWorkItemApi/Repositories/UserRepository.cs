using Microsoft.EntityFrameworkCore;
using MyWorkItemApi.Data;
using MyWorkItemApi.Entities;
using MyWorkItemApi.Repositories.Interface;

namespace MyWorkItemApi.Repositories;

public sealed class UserRepository(WorkItemsDbContext db) : IUserRepository
{
    public Task<User?> FindByLoginNameAsync(string loginName, CancellationToken cancellationToken) =>
        db.Users.AsNoTracking().SingleOrDefaultAsync(user => user.LoginName == loginName, cancellationToken);
}
