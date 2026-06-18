using PruebaTecnicaCsti.Application.Common.Models;
using PruebaTecnicaCsti.Domain.Entities;

namespace PruebaTecnicaCsti.Application.Abstractions.Persistence;

public interface IProductRepository
{
    Task<Product?> GetByIdAsync(Guid id, CancellationToken cancellationToken);

    Task<PagedResult<Product>> GetPagedAsync(
        int pageNumber,
        int pageSize,
        string? searchTerm,
        CancellationToken cancellationToken);

    Task<Product> AddAsync(Product product, CancellationToken cancellationToken);
    Task<Product> UpdateAsync(Product product, CancellationToken cancellationToken);
    Task SoftDeleteAsync(Product product, CancellationToken cancellationToken);
}
