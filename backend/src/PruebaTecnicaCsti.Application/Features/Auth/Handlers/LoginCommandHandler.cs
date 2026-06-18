using MediatR;
using PruebaTecnicaCsti.Application.Abstractions.Authentication;
using PruebaTecnicaCsti.Application.Abstractions.Persistence;
using PruebaTecnicaCsti.Application.Features.Auth.Commands;
using PruebaTecnicaCsti.Application.Features.Auth.Responses;

namespace PruebaTecnicaCsti.Application.Features.Auth.Handlers;

public sealed class LoginCommandHandler(
    IUserRepository userRepository,
    IPasswordHasher passwordHasher,
    IJwtTokenGenerator jwtTokenGenerator) : IRequestHandler<LoginCommand, LoginResponse>
{
    public async Task<LoginResponse> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        var user = await userRepository.GetByEmailAsync(request.Email, cancellationToken);

        if (user is null || !user.IsActive || !passwordHasher.Verify(request.Password, user.Password))
        {
            throw new UnauthorizedAccessException("Invalid credentials.");
        }

        var authToken = jwtTokenGenerator.Generate(user);

        return new LoginResponse(
            user.Id,
            user.Email,
            authToken.Token,
            authToken.ExpiresAtUtc);
    }
}
