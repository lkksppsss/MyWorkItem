using Microsoft.AspNetCore.Identity;
using MyWorkItemApi.Entities;
using MyWorkItemApi.Repositories.Interface;

namespace MyWorkItemApi.Services;

public sealed class LoginService(IUserRepository users, IPasswordHasher<User> passwordHasher)
{
    public async Task<User?> AuthenticateAsync(string loginName, string password, CancellationToken cancellationToken)
    {
        var user = await users.FindByLoginNameAsync(loginName.Trim(), cancellationToken);
        if (user is null || passwordHasher.VerifyHashedPassword(user, user.PasswordHash, password)
            == PasswordVerificationResult.Failed)
        {
            return null;
        }

        return user;
    }
}
