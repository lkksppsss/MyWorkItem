using System.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MyWorkItemApi.Entities;
using MyWorkItemApi.Enums;
using MyWorkItemApi.Repositories.Interface;

namespace MyWorkItemApi.Data;

internal static class DevelopmentUsers
{
    internal static async Task InitializeAsync(IServiceProvider services)
    {
        var db = services.GetRequiredService<WorkItemsDbContext>();
        var users = services.GetRequiredService<IUserRepository>();
        var hasher = services.GetRequiredService<IPasswordHasher<User>>();
        await using var transaction = await db.Database.BeginTransactionAsync(IsolationLevel.Serializable);

        foreach (var (loginName, role) in new[] { ("demo-a", UserRole.Admin), ("demo-b", UserRole.User) })
        {
            if (await users.FindByLoginNameAsync(loginName, CancellationToken.None) is not null)
            {
                continue;
            }

            var user = new User { LoginName = loginName, PasswordHash = "", Role = role };
            user.PasswordHash = hasher.HashPassword(user, "123456789");
            db.Users.Add(user);
        }

        await db.SaveChangesAsync();
        await transaction.CommitAsync();
    }
}
