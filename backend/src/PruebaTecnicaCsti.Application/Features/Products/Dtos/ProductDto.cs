namespace PruebaTecnicaCsti.Application.Features.Products.Dtos;

/// <summary>
/// Represents the product data returned to API consumers.
/// </summary>
/// <param name="Id">Product unique identifier.</param>
/// <param name="Name">Product display name.</param>
/// <param name="Price">Current unit price.</param>
/// <param name="IsActive">Indicates whether the product is active and visible to queries.</param>
/// <param name="CreatedAtUtc">UTC timestamp when the product was created.</param>
/// <param name="UpdatedAtUtc">UTC timestamp when the product was last updated.</param>
/// <param name="CreatedBy">Application user or process that created the record.</param>
/// <param name="UpdatedBy">Application user or process that last updated the record.</param>
public sealed record ProductDto(
    Guid Id,
    string Name,
    decimal Price,
    bool IsActive,
    DateTime CreatedAtUtc,
    DateTime? UpdatedAtUtc,
    string CreatedBy,
    string? UpdatedBy);
