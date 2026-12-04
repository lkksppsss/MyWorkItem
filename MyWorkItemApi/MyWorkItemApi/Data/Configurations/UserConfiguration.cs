using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MyWorkItemApi.Entities;
using MyWorkItemApi.Enums;

namespace MyWorkItemApi.Data.Configurations;

internal sealed class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.Property(user => user.LoginName).HasMaxLength(100);
        builder.Property(user => user.PasswordHash).HasMaxLength(512);
        builder.Property(user => user.Role).HasConversion<string>().HasMaxLength(16);
        builder.HasIndex(user => user.LoginName).IsUnique();
        builder.ToTable(table => table.HasCheckConstraint(
            "CK_Users_Role", $"[Role] IN ('{nameof(UserRole.User)}', '{nameof(UserRole.Admin)}', '{nameof(UserRole.SuperAdmin)}')"));
    }
}
