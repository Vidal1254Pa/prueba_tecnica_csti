using MediatR;
using PruebaTecnicaCsti.Application.Features.Users.Dtos;

namespace PruebaTecnicaCsti.Application.Features.Users.Commands;

/// <summary>
/// Represents the payload required to create a new user account.
/// </summary>
/// <param name="Email">User email address. The value is normalized to lowercase before persistence.</param>
/// <param name="Password">Plain-text password that will be hashed before persistence.</param>
public sealed record CreateUserCommand(
    string Email,
    string Password) : IRequest<UserDto>;
