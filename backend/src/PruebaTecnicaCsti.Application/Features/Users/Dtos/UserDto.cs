namespace PruebaTecnicaCsti.Application.Features.Users.Dtos;

/// <summary>
/// Represents the user data returned to API consumers.
/// </summary>
/// <param name="Id">User unique identifier.</param>
/// <param name="Email">Normalized email address.</param>
/// <param name="IsActive">Indicates whether the user account is active.</param>
/// <param name="CreatedAtUtc">UTC timestamp when the user was created.</param>
/// <param name="UpdatedAtUtc">UTC timestamp when the user was last updated.</param>
/// <param name="CreatedBy">Application user or process that created the record.</param>
/// <param name="UpdatedBy">Application user or process that last updated the record.</param>
public sealed record UserDto(
    Guid Id,
    string Email,
    bool IsActive,
    DateTime CreatedAtUtc,
    DateTime? UpdatedAtUtc,
    string CreatedBy,
    string? UpdatedBy);
