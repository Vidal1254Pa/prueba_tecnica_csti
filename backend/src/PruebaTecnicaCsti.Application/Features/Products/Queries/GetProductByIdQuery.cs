using MediatR;
using PruebaTecnicaCsti.Application.Features.Products.Dtos;

namespace PruebaTecnicaCsti.Application.Features.Products.Queries;

public sealed record GetProductByIdQuery(Guid Id) : IRequest<ProductDto?>;
