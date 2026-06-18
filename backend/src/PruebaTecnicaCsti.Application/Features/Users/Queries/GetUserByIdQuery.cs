using MediatR;
using PruebaTecnicaCsti.Application.Features.Users.Dtos;

namespace PruebaTecnicaCsti.Application.Features.Users.Queries;

public sealed record GetUserByIdQuery(Guid Id) : IRequest<UserDto?>;
