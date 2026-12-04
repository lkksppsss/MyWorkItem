using MyWorkItemApi.Entities;

namespace MyWorkItemApi.Repositories.Interface;

public interface IUserRepository
{
    Task<User?> FindByLoginNameAsync(string loginName, CancellationToken cancellationToken);
}
