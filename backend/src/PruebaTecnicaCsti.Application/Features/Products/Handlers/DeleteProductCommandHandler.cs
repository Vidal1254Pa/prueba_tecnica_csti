using MediatR;
using PruebaTecnicaCsti.Application.Abstractions.Persistence;
using PruebaTecnicaCsti.Application.Features.Products.Commands;

namespace PruebaTecnicaCsti.Application.Features.Products.Handlers;

public sealed class DeleteProductCommandHandler(IProductRepository productRepository) : IRequestHandler<DeleteProductCommand>
{
    public async Task Handle(DeleteProductCommand request, CancellationToken cancellationToken)
    {
        var product = await productRepository.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new KeyNotFoundException("Product was not found.");

        await productRepository.SoftDeleteAsync(product, cancellationToken);
    }
}
