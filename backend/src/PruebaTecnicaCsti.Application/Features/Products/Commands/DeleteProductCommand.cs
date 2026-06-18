using MediatR;

namespace PruebaTecnicaCsti.Application.Features.Products.Commands;

public sealed record DeleteProductCommand(Guid Id) : IRequest;
