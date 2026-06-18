using PruebaTecnicaCsti.Application.Common.Models;
using PruebaTecnicaCsti.Domain.Entities;

namespace PruebaTecnicaCsti.Application.Abstractions.Persistence;

public interface IUserRepository
{
    Task<User?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken);
    Task<bool> ExistsByEmailAsync(string email, Guid? excludedId, CancellationToken cancellationToken);
    Task<PagedResult<User>> GetPagedAsync(int pageNumber, int pageSize, string? searchTerm, CancellationToken cancellationToken);
    Task<User> AddAsync(User user, CancellationToken cancellationToken);
    Task<User> UpdateAsync(User user, CancellationToken cancellationToken);
    Task SoftDeleteAsync(User user, CancellationToken cancellationToken);
}
