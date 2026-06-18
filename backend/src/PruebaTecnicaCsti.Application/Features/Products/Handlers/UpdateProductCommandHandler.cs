using MediatR;
using PruebaTecnicaCsti.Application.Abstractions.Persistence;
using PruebaTecnicaCsti.Application.Features.Products.Commands;
using PruebaTecnicaCsti.Application.Features.Products.Dtos;

namespace PruebaTecnicaCsti.Application.Features.Products.Handlers;

public sealed class UpdateProductCommandHandler(IProductRepository productRepository)
    : IRequestHandler<UpdateProductCommand, ProductDto>
{
    public async Task<ProductDto> Handle(UpdateProductCommand request, CancellationToken cancellationToken)
    {
        var product = await productRepository.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new KeyNotFoundException("Product was not found.");

        product.UpdateDetails(request.Name, request.Price);

        var updatedProduct = await productRepository.UpdateAsync(product, cancellationToken);
        return updatedProduct.ToDto();
    }
}
