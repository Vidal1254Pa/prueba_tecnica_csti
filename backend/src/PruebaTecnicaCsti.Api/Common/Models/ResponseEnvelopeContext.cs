using PruebaTecnicaCsti.Application.Common.Models;

namespace PruebaTecnicaCsti.Api.Common.Models;

public static class ResponseEnvelopeContext
{
    private const string MessageKey = "__api_message";
    private const string PaginationKey = "__api_pagination";
    private const string ErrorCodeKey = "__api_error_code";
    private const string ErrorDetailsKey = "__api_error_details";

    public static void SetResponseMessage(this HttpContext httpContext, string message)
    {
        httpContext.Items[MessageKey] = message;
    }

    public static string? GetResponseMessage(this HttpContext httpContext)
    {
        return httpContext.Items.TryGetValue(MessageKey, out var value) ? value as string : null;
    }

    public static void SetPaginationMeta<T>(this HttpContext httpContext, PagedResult<T> result)
    {
        httpContext.Items[PaginationKey] = ApiEnvelopeFactory.CreatePaginationMeta(result);
    }

    public static PaginationMeta? GetPaginationMeta(this HttpContext httpContext)
    {
        return httpContext.Items.TryGetValue(PaginationKey, out var value) ? value as PaginationMeta : null;
    }

    public static void SetError(this HttpContext httpContext, string? code, object? details = null)
    {
        httpContext.Items[ErrorCodeKey] = code;
        httpContext.Items[ErrorDetailsKey] = details;
    }

    public static ApiErrorPayload GetErrorPayload(this HttpContext httpContext)
    {
        var code = httpContext.Items.TryGetValue(ErrorCodeKey, out var errorCode) ? errorCode as string : null;
        var details = httpContext.Items.TryGetValue(ErrorDetailsKey, out var errorDetails) ? errorDetails : null;

        return new ApiErrorPayload
        {
            Code = code,
            Details = details
        };
    }
}
