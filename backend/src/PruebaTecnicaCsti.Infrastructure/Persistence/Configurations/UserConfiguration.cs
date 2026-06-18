using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PruebaTecnicaCsti.Domain.Entities;

namespace PruebaTecnicaCsti.Infrastructure.Persistence.Configurations;

public sealed class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("Users");
        builder.HasQueryFilter(user => user.IsActive);

        builder.HasKey(user => user.Id);

        builder.Property(user => user.Email)
            .HasMaxLength(150)
            .IsRequired();

        builder.HasIndex(user => user.Email)
            .IsUnique();

        builder.Property(user => user.Password)
            .HasMaxLength(512)
            .IsRequired();

        builder.Property(user => user.CreatedBy)
            .HasMaxLength(150)
            .IsRequired();

        builder.Property(user => user.UpdatedBy)
            .HasMaxLength(150);
    }
}
