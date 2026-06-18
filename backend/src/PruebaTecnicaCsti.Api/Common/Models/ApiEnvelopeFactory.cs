using Microsoft.AspNetCore.Mvc;
using PruebaTecnicaCsti.Application.Common.Models;

namespace PruebaTecnicaCsti.Api.Common.Models;

public static class ApiEnvelopeFactory
{
    public static PaginationMeta CreatePaginationMeta<T>(PagedResult<T> result)
    {
        return new PaginationMeta
        {
            Page = result.PageNumber,
            Limit = result.PageSize,
            Total = result.TotalCount,
            TotalPages = result.TotalPages,
            HasNextPage = result.HasNextPage,
            HasPreviousPage = result.HasPreviousPage
        };
    }

    public static ApiEnvelope<TData, TMeta> Create<TData, TMeta>(
        HttpContext httpContext,
        int statusCode,
        bool success,
        string message,
        TData? data,
        TMeta? meta,
        ApiErrorPayload? error)
    {
        return new ApiEnvelope<TData, TMeta>
        {
            StatusCode = statusCode,
            Success = success,
            Message = message,
            Data = data,
            Meta = meta,
            Error = error,
            Timestamp = DateTime.UtcNow.ToString("O"),
            Path = httpContext.Request.Path.HasValue
                ? httpContext.Request.Path.Value!.ToLowerInvariant()
                : string.Empty
        };
    }
}
