using MyWorkItemApi.Enums;

namespace MyWorkItemApi.Entities;

public sealed class User
{
    public long Id { get; set; }
    public required string LoginName { get; init; }
    public required string PasswordHash { get; set; }
    public required UserRole Role { get; set; }
}
