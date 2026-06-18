using MediatR;
using PruebaTecnicaCsti.Application.Features.Products.Dtos;

namespace PruebaTecnicaCsti.Application.Features.Products.Commands;

/// <summary>
/// Represents the payload required to update an existing product.
/// </summary>
/// <param name="Id">Unique identifier of the product to update.</param>
/// <param name="Name">Updated display name of the product.</param>
/// <param name="Price">Updated unit price of the product.</param>
public sealed record UpdateProductCommand(
    Guid Id,
    string Name,
    decimal Price) : IRequest<ProductDto>;
