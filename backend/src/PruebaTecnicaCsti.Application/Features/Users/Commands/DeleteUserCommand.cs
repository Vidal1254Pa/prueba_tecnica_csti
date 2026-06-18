using MediatR;

namespace PruebaTecnicaCsti.Application.Features.Users.Commands;

public sealed record DeleteUserCommand(Guid Id) : IRequest;
