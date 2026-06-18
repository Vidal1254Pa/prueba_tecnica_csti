using MediatR;
using PruebaTecnicaCsti.Application.Features.Products.Dtos;

namespace PruebaTecnicaCsti.Application.Features.Products.Commands;

/// <summary>
/// Represents the payload required to create a new product.
/// </summary>
/// <param name="Name">Display name of the product.</param>
/// <param name="Price">Unit price of the product.</param>
public sealed record CreateProductCommand(
    string Name,
    decimal Price) : IRequest<ProductDto>;
