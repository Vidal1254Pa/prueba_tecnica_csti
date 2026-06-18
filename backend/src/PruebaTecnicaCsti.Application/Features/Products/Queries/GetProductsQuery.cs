using MediatR;
using PruebaTecnicaCsti.Application.Common.Models;
using PruebaTecnicaCsti.Application.Features.Products.Dtos;

namespace PruebaTecnicaCsti.Application.Features.Products.Queries;

public sealed record GetProductsQuery(
    int PageNumber = 1,
    int PageSize = 10,
    string? SearchTerm = null) : IRequest<PagedResult<ProductDto>>;
