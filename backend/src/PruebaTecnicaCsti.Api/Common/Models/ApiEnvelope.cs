namespace PruebaTecnicaCsti.Api.Common.Models;

/// <summary>
/// Represents machine-readable error details for a failed API operation.
/// </summary>
public sealed class ApiErrorPayload
{
    /// <summary>
    /// Gets the stable application error code.
    /// </summary>
    public string? Code { get; init; }

    /// <summary>
    /// Gets additional diagnostic information for the failure.
    /// </summary>
    public object? Details { get; init; }
}

/// <summary>
/// Represents pagination metadata for list responses.
/// </summary>
public sealed class PaginationMeta
{
    /// <summary>
    /// Gets the current page number.
    /// </summary>
    public int Page { get; init; }

    /// <summary>
    /// Gets the number of items requested per page.
    /// </summary>
    public int Limit { get; init; }

    /// <summary>
    /// Gets the total amount of items available in the data source.
    /// </summary>
    public int Total { get; init; }

    /// <summary>
    /// Gets the total amount of pages available for the current query.
    /// </summary>
    public int TotalPages { get; init; }

    /// <summary>
    /// Gets a value indicating whether another page exists after the current page.
    /// </summary>
    public bool HasNextPage { get; init; }

    /// <summary>
    /// Gets a value indicating whether a page exists before the current page.
    /// </summary>
    public bool HasPreviousPage { get; init; }
}

/// <summary>
/// Represents the standard API envelope returned by all API endpoints.
/// </summary>
/// <typeparam name="TData">Payload type stored in the <see cref="Data"/> property.</typeparam>
/// <typeparam name="TMeta">Metadata type stored in the <see cref="Meta"/> property.</typeparam>
public sealed class ApiEnvelope<TData, TMeta>
{
    /// <summary>
    /// Gets the HTTP status code associated with the response.
    /// </summary>
    public int StatusCode { get; init; }

    /// <summary>
    /// Gets a value indicating whether the operation completed successfully.
    /// </summary>
    public bool Success { get; init; }

    /// <summary>
    /// Gets the human-readable result message.
    /// </summary>
    public string Message { get; init; } = string.Empty;

    /// <summary>
    /// Gets the response payload.
    /// </summary>
    public TData? Data { get; init; }

    /// <summary>
    /// Gets additional metadata for the response, such as pagination details.
    /// </summary>
    public TMeta? Meta { get; init; }

    /// <summary>
    /// Gets error details when the operation fails.
    /// </summary>
    public ApiErrorPayload? Error { get; init; }

    /// <summary>
    /// Gets the UTC timestamp when the envelope was generated.
    /// </summary>
    public string Timestamp { get; init; } = string.Empty;

    /// <summary>
    /// Gets the lowercase request path associated with the response.
    /// </summary>
    public string Path { get; init; } = string.Empty;
}
