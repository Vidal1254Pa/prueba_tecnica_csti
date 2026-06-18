namespace PruebaTecnicaCsti.Application.Features.Auth.Responses;

/// <summary>
/// Represents the authenticated session details returned after a successful login.
/// </summary>
/// <param name="UserId">Authenticated user identifier.</param>
/// <param name="Email">Normalized email of the authenticated user.</param>
/// <param name="Token">Generated JWT access token.</param>
/// <param name="ExpiresAtUtc">UTC timestamp when the token expires.</param>
public sealed record LoginResponse(
    Guid UserId,
    string Email,
    string Token,
    DateTime ExpiresAtUtc);
