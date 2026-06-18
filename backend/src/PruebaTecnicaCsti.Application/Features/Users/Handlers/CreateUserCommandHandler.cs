using MediatR;
using PruebaTecnicaCsti.Application.Abstractions.Authentication;
using PruebaTecnicaCsti.Application.Abstractions.Persistence;
using PruebaTecnicaCsti.Application.Features.Users.Commands;
using PruebaTecnicaCsti.Application.Features.Users.Dtos;
using PruebaTecnicaCsti.Domain.Entities;

namespace PruebaTecnicaCsti.Application.Features.Users.Handlers;

public sealed class CreateUserCommandHandler(
    IUserRepository userRepository,
    IPasswordHasher passwordHasher) : IRequestHandler<CreateUserCommand, UserDto>
{
    public async Task<UserDto> Handle(CreateUserCommand request, CancellationToken cancellationToken)
    {
        var normalizedEmail = request.Email.Trim().ToLowerInvariant();

        if (await userRepository.ExistsByEmailAsync(normalizedEmail, null, cancellationToken))
        {
            throw new InvalidOperationException("A user with the same email already exists.");
        }

        var user = User.Create(
            normalizedEmail,
            passwordHasher.Hash(request.Password));

        var createdUser = await userRepository.AddAsync(user, cancellationToken);
        return createdUser.ToDto();
    }
}
