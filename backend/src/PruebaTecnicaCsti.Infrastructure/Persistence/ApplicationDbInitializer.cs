using Microsoft.EntityFrameworkCore;
using PruebaTecnicaCsti.Application.Abstractions.Authentication;
using PruebaTecnicaCsti.Domain.Entities;

namespace PruebaTecnicaCsti.Infrastructure.Persistence;

public sealed class ApplicationDbInitializer(
    AppDbContext dbContext,
    IPasswordHasher passwordHasher)
{
    private const string AdminEmail = "admin@csti.local";
    private const string AdminPassword = "Admin123*";

    public async Task InitialiseAsync(CancellationToken cancellationToken = default)
    {
        await dbContext.Database.MigrateAsync(cancellationToken);

        var adminUser = await dbContext.Users
            .IgnoreQueryFilters()
            .SingleOrDefaultAsync(user => user.Email == AdminEmail, cancellationToken);

        if (adminUser is null)
        {
            dbContext.Users.Add(User.Create(AdminEmail, passwordHasher.Hash(AdminPassword)));
        }
        else if (!adminUser.IsActive)
        {
            adminUser.IsActive = true;
        }

        if (!await dbContext.Products.AnyAsync(cancellationToken))
        {
            dbContext.Products.AddRange(
                Product.Create("Laptop", 4200.50m),
                Product.Create("Monitor", 1150.00m),
                Product.Create("Keyboard", 450.00m));
        }

        await dbContext.SaveChangesAsync(cancellationToken);
    }
}
