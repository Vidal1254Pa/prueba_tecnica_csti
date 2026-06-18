using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PruebaTecnicaCsti.Domain.Entities;

namespace PruebaTecnicaCsti.Infrastructure.Persistence.Configurations;

public sealed class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.ToTable("Products");
        builder.HasQueryFilter(product => product.IsActive);

        builder.HasKey(product => product.Id);

        builder.Property(product => product.Name)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(product => product.Price)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(product => product.CreatedBy)
            .HasMaxLength(150)
            .IsRequired();

        builder.Property(product => product.UpdatedBy)
            .HasMaxLength(150);
    }
}
