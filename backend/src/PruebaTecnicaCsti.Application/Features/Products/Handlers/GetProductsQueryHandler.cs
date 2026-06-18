using MediatR;
using PruebaTecnicaCsti.Application.Abstractions.Persistence;
using PruebaTecnicaCsti.Application.Common.Models;
using PruebaTecnicaCsti.Application.Features.Products.Dtos;
using PruebaTecnicaCsti.Application.Features.Products.Queries;

namespace PruebaTecnicaCsti.Application.Features.Products.Handlers;

public sealed class GetProductsQueryHandler(IProductRepository productRepository)
    : IRequestHandler<GetProductsQuery, PagedResult<ProductDto>>
{
    public async Task<PagedResult<ProductDto>> Handle(GetProductsQuery request, CancellationToken cancellationToken)
    {
        var pageNumber = request.PageNumber <= 0 ? 1 : request.PageNumber;
        var pageSize = request.PageSize switch
        {
            <= 0 => 10,
            > 100 => 100,
            _ => request.PageSize
        };

        var products = await productRepository.GetPagedAsync(
            pageNumber,
            pageSize,
            request.SearchTerm,
            cancellationToken);

        return new PagedResult<ProductDto>(
            products.Items.Select(product => product.ToDto()).ToArray(),
            products.PageNumber,
            products.PageSize,
            products.TotalCount);
    }
}
