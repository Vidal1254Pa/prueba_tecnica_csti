using Microsoft.EntityFrameworkCore;
using PruebaTecnicaCsti.Application.Abstractions.Common;
using PruebaTecnicaCsti.Domain.Common;

namespace PruebaTecnicaCsti.Infrastructure.Persistence;

public sealed class AppDbContext(
    DbContextOptions<AppDbContext> options,
    ICurrentUserService currentUserService) : DbContext(options)
{
    public DbSet<Domain.Entities.User> Users => Set<Domain.Entities.User>();
    public DbSet<Domain.Entities.Product> Products => Set<Domain.Entities.Product>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        var utcNow = DateTime.UtcNow;
        var currentIdentifier = currentUserService.GetCurrentIdentifier();

        foreach (var entry in ChangeTracker.Entries<BaseAuditableEntity>())
        {
            if (entry.State == EntityState.Added)
            {
                EnsureEntityId(entry.Entity);
                entry.Entity.CreatedAtUtc = utcNow;
                entry.Entity.CreatedBy = currentIdentifier;
            }

            if (entry.State == EntityState.Modified)
            {
                entry.Entity.UpdatedAtUtc = utcNow;
                entry.Entity.UpdatedBy = currentIdentifier;
            }
        }

        return base.SaveChangesAsync(cancellationToken);
    }

    private static void EnsureEntityId(object entity)
    {
        var idProperty = entity.GetType().GetProperty("Id");
        if (idProperty is null || idProperty.PropertyType != typeof(Guid))
        {
            return;
        }

        var currentId = (Guid)(idProperty.GetValue(entity) ?? Guid.Empty);
        if (currentId == Guid.Empty)
        {
            idProperty.SetValue(entity, Guid.NewGuid());
        }
    }
}
