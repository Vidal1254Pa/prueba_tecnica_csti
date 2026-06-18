using MediatR;
using PruebaTecnicaCsti.Application.Abstractions.Persistence;
using PruebaTecnicaCsti.Application.Common.Models;
using PruebaTecnicaCsti.Application.Features.Users.Dtos;
using PruebaTecnicaCsti.Application.Features.Users.Queries;

namespace PruebaTecnicaCsti.Application.Features.Users.Handlers;

public sealed class GetUsersQueryHandler(IUserRepository userRepository)
    : IRequestHandler<GetUsersQuery, PagedResult<UserDto>>
{
    public async Task<PagedResult<UserDto>> Handle(GetUsersQuery request, CancellationToken cancellationToken)
    {
        var pageNumber = request.PageNumber <= 0 ? 1 : request.PageNumber;
        var pageSize = request.PageSize switch
        {
            <= 0 => 10,
            > 100 => 100,
            _ => request.PageSize
        };

        var users = await userRepository.GetPagedAsync(pageNumber, pageSize, request.SearchTerm, cancellationToken);

        return new PagedResult<UserDto>(
            users.Items.Select(user => user.ToDto()).ToArray(),
            users.PageNumber,
            users.PageSize,
            users.TotalCount);
    }
}
