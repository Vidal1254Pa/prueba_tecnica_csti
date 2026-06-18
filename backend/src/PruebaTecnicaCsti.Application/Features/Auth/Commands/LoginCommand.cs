using MediatR;
using PruebaTecnicaCsti.Application.Features.Auth.Responses;

namespace PruebaTecnicaCsti.Application.Features.Auth.Commands;

/// <summary>
/// Represents the credentials required to authenticate a user.
/// </summary>
/// <param name="Email">User email address used as login identifier.</param>
/// <param name="Password">Plain-text password that will be validated against the stored hash.</param>
public sealed record LoginCommand(string Email, string Password) : IRequest<LoginResponse>;
