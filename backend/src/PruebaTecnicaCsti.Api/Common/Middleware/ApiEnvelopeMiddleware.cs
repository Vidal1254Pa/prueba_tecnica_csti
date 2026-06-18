using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using PruebaTecnicaCsti.Api.Common.Models;

namespace PruebaTecnicaCsti.Api.Common.Middleware;

public sealed class ApiEnvelopeMiddleware(RequestDelegate next, ILogger<ApiEnvelopeMiddleware> logger)
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        WriteIndented = false
    };

    public async Task InvokeAsync(HttpContext httpContext)
    {
        if (!IsApiRequest(httpContext.Request.Path))
        {
            await next(httpContext);
            return;
        }

        var originalBodyStream = httpContext.Response.Body;
        await using var responseBodyStream = new MemoryStream();
        httpContext.Response.Body = responseBodyStream;

        try
        {
            await next(httpContext);
            await WriteWrappedResponseAsync(httpContext, originalBodyStream, responseBodyStream);
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Unhandled exception for request {Path}", httpContext.Request.Path);
            httpContext.Response.Body = originalBodyStream;
            await WriteExceptionEnvelopeAsync(httpContext, exception);
        }
    }

    private static bool IsApiRequest(PathString path)
    {
        return path.StartsWithSegments("/api", StringComparison.OrdinalIgnoreCase);
    }

    private static async Task WriteWrappedResponseAsync(HttpContext httpContext, Stream originalBodyStream, MemoryStream responseBodyStream)
    {
        responseBodyStream.Seek(0, SeekOrigin.Begin);
        var responseBody = await new StreamReader(responseBodyStream).ReadToEndAsync();
        httpContext.Response.Body = originalBodyStream;

        if (ShouldSkipWrapping(httpContext.Response.ContentType))
        {
            if (!string.IsNullOrWhiteSpace(responseBody))
            {
                await httpContext.Response.WriteAsync(responseBody);
            }

            return;
        }

        var statusCode = httpContext.Response.StatusCode;
        var success = statusCode is >= 200 and < 300;
        var bodyElement = ParseBody(responseBody);

        object? data = null;
        object? meta = null;
        ApiErrorPayload? error = null;
        var message = httpContext.GetResponseMessage() ?? GetDefaultMessage(statusCode, success);

        if (success)
        {
            data = bodyElement;
            meta = httpContext.GetPaginationMeta();
        }
        else
        {
            data = null;
            error = BuildErrorPayload(httpContext, bodyElement);
            message = ExtractErrorMessage(bodyElement) ?? message;
        }

        var envelope = ApiEnvelopeFactory.Create(
            httpContext,
            statusCode,
            success,
            message,
            data,
            meta,
            error);

        httpContext.Response.ContentType = "application/json; charset=utf-8";
        await JsonSerializer.SerializeAsync(httpContext.Response.Body, envelope, JsonOptions);
    }

    private static bool ShouldSkipWrapping(string? contentType)
    {
        return !string.IsNullOrWhiteSpace(contentType) &&
               !contentType.Contains("application/json", StringComparison.OrdinalIgnoreCase) &&
               !contentType.Contains("application/problem+json", StringComparison.OrdinalIgnoreCase);
    }

    private static JsonElement? ParseBody(string responseBody)
    {
        if (string.IsNullOrWhiteSpace(responseBody))
        {
            return null;
        }

        using var document = JsonDocument.Parse(responseBody);
        return document.RootElement.Clone();
    }

    private static ApiErrorPayload BuildErrorPayload(HttpContext httpContext, JsonElement? bodyElement)
    {
        var contextPayload = httpContext.GetErrorPayload();

        return new ApiErrorPayload
        {
            Code = contextPayload.Code,
            Details = contextPayload.Details ?? bodyElement
        };
    }

    private static string? ExtractErrorMessage(JsonElement? bodyElement)
    {
        if (bodyElement is not { ValueKind: JsonValueKind.Object } body)
        {
            return null;
        }

        if (body.TryGetProperty("message", out var message))
        {
            return message.GetString();
        }

        if (body.TryGetProperty("title", out var title))
        {
            return title.GetString();
        }

        if (body.TryGetProperty("detail", out var detail))
        {
            return detail.GetString();
        }

        return null;
    }

    private static string GetDefaultMessage(int statusCode, bool success)
    {
        if (success)
        {
            return statusCode switch
            {
                StatusCodes.Status201Created => "Resource created successfully.",
                _ => "Request completed successfully."
            };
        }

        return statusCode switch
        {
            StatusCodes.Status400BadRequest => "The request is invalid.",
            StatusCodes.Status401Unauthorized => "Authentication is required to access this resource.",
            StatusCodes.Status403Forbidden => "You do not have permission to access this resource.",
            StatusCodes.Status404NotFound => "The requested resource was not found.",
            StatusCodes.Status409Conflict => "The request could not be completed because of a conflict.",
            _ => "The request could not be completed."
        };
    }

    private static async Task WriteExceptionEnvelopeAsync(HttpContext httpContext, Exception exception)
    {
        var (statusCode, code, message) = exception switch
        {
            UnauthorizedAccessException => (StatusCodes.Status401Unauthorized, "auth_invalid_credentials", exception.Message),
            KeyNotFoundException => (StatusCodes.Status404NotFound, "resource_not_found", exception.Message),
            InvalidOperationException => (StatusCodes.Status409Conflict, "business_conflict", exception.Message),
            _ => (StatusCodes.Status500InternalServerError, "server_error", "An unexpected error occurred while processing the request.")
        };

        httpContext.Response.StatusCode = statusCode;
        httpContext.Response.ContentType = "application/json; charset=utf-8";

        var envelope = ApiEnvelopeFactory.Create<object?, object?>(
            httpContext,
            statusCode,
            false,
            message,
            null,
            null,
            new ApiErrorPayload
            {
                Code = code,
                Details = exception.Message
            });

        await JsonSerializer.SerializeAsync(httpContext.Response.Body, envelope, JsonOptions);
    }
}
