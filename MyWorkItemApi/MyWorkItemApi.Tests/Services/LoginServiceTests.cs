using Microsoft.AspNetCore.Identity;
using MyWorkItemApi.Entities;
using MyWorkItemApi.Enums;
using MyWorkItemApi.Repositories.Interface;
using MyWorkItemApi.Services;
using NSubstitute;

namespace MyWorkItemApi.Tests.Services;

[TestClass]
public sealed class LoginServiceTests
{
    private readonly IUserRepository users = Substitute.For<IUserRepository>();
    private readonly PasswordHasher<User> hasher = new();

    [TestMethod]
    [DataRow("test-password", true)]
    [DataRow("wrong-password", false)]
    public async Task AuthenticateAsync_MatchesPasswordAgainstStoredHash(string password, bool expectedSuccess)
    {
        var user = new User { LoginName = "test-user", Role = UserRole.User, PasswordHash = "" };
        user.PasswordHash = hasher.HashPassword(user, "test-password");
        users.FindByLoginNameAsync("test-user", CancellationToken.None).Returns(user);

        var result = await new LoginService(users, hasher)
            .AuthenticateAsync("  test-user  ", password, CancellationToken.None);

        Assert.AreEqual(expectedSuccess ? user : null, result);
    }

    [TestMethod]
    public async Task AuthenticateAsync_UnknownAccount_ReturnsNull()
    {
        users.FindByLoginNameAsync("missing", CancellationToken.None).Returns((User?)null);

        var result = await new LoginService(users, hasher)
            .AuthenticateAsync("missing", "test-password", CancellationToken.None);

        Assert.IsNull(result);
    }
}
