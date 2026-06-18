using MediatR;
using PruebaTecnicaCsti.Application.Common.Models;
using PruebaTecnicaCsti.Application.Features.Users.Dtos;

namespace PruebaTecnicaCsti.Application.Features.Users.Queries;

public sealed record GetUsersQuery(
    int PageNumber = 1,
    int PageSize = 10,
    string? SearchTerm = null) : IRequest<PagedResult<UserDto>>;
