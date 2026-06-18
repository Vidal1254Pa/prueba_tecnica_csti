using MediatR;
using PruebaTecnicaCsti.Application.Abstractions.Authentication;
using PruebaTecnicaCsti.Application.Abstractions.Persistence;
using PruebaTecnicaCsti.Application.Features.Users.Commands;
using PruebaTecnicaCsti.Application.Features.Users.Dtos;

namespace PruebaTecnicaCsti.Application.Features.Users.Handlers;

public sealed class UpdateUserCommandHandler(
    IUserRepository userRepository,
    IPasswordHasher passwordHasher) : IRequestHandler<UpdateUserCommand, UserDto>
{
    public async Task<UserDto> Handle(UpdateUserCommand request, CancellationToken cancellationToken)
    {
        var user = await userRepository.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new KeyNotFoundException("User was not found.");

        var normalizedEmail = request.Email.Trim().ToLowerInvariant();

        if (await userRepository.ExistsByEmailAsync(normalizedEmail, request.Id, cancellationToken))
        {
            throw new InvalidOperationException("A user with the same email already exists.");
        }

        user.UpdateDetails(
            normalizedEmail,
            string.IsNullOrWhiteSpace(request.Password) ? null : passwordHasher.Hash(request.Password));

        var updatedUser = await userRepository.UpdateAsync(user, cancellationToken);
        return updatedUser.ToDto();
    }
}
