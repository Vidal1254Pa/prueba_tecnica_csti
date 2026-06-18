using PruebaTecnicaCsti.Domain.Entities;

namespace PruebaTecnicaCsti.Application.Features.Products.Dtos;

public static class ProductMappings
{
    public static ProductDto ToDto(this Product product)
    {
        return new ProductDto(
            product.Id,
            product.Name,
            product.Price,
            product.IsActive,
            product.CreatedAtUtc,
            product.UpdatedAtUtc,
            product.CreatedBy,
            product.UpdatedBy);
    }
}
