using MediatR;
using PruebaTecnicaCsti.Application.Features.Users.Dtos;

namespace PruebaTecnicaCsti.Application.Features.Users.Commands;

/// <summary>
/// Represents the payload required to update an existing user account.
/// </summary>
/// <param name="Id">Unique identifier of the user to update.</param>
/// <param name="Email">Updated user email address. The value is normalized to lowercase before persistence.</param>
/// <param name="Password">Optional new plain-text password. When omitted, the current password remains unchanged.</param>
public sealed record UpdateUserCommand(
    Guid Id,
    string Email,
    string? Password) : IRequest<UserDto>;
