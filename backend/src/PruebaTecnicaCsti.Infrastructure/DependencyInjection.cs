using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using PruebaTecnicaCsti.Application.Abstractions.Authentication;
using PruebaTecnicaCsti.Application.Abstractions.Common;
using PruebaTecnicaCsti.Application.Abstractions.Persistence;
using PruebaTecnicaCsti.Infrastructure.Authentication;
using PruebaTecnicaCsti.Infrastructure.Persistence;
using PruebaTecnicaCsti.Infrastructure.Persistence.Repositories;
using PruebaTecnicaCsti.Infrastructure.Services;

namespace PruebaTecnicaCsti.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddHttpContextAccessor();

        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

        services.AddScoped<ICurrentUserService, CurrentUserService>();
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IProductRepository, ProductRepository>();
        services.AddScoped<IPasswordHasher, Pbkdf2PasswordHasher>();
        services.AddScoped<IJwtTokenGenerator, JwtTokenGenerator>();
        services.AddScoped<ApplicationDbInitializer>();

        return services;
    }
}
