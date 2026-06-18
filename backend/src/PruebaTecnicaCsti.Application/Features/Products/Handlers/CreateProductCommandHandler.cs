using MediatR;
using PruebaTecnicaCsti.Application.Abstractions.Persistence;
using PruebaTecnicaCsti.Application.Features.Products.Commands;
using PruebaTecnicaCsti.Application.Features.Products.Dtos;
using PruebaTecnicaCsti.Domain.Entities;

namespace PruebaTecnicaCsti.Application.Features.Products.Handlers;

public sealed class CreateProductCommandHandler(IProductRepository productRepository)
    : IRequestHandler<CreateProductCommand, ProductDto>
{
    public async Task<ProductDto> Handle(CreateProductCommand request, CancellationToken cancellationToken)
    {
        var product = Product.Create(request.Name, request.Price);

        var createdProduct = await productRepository.AddAsync(product, cancellationToken);
        return createdProduct.ToDto();
    }
}
