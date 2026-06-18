using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using PruebaTecnicaCsti.Application.Abstractions.Common;

namespace PruebaTecnicaCsti.Infrastructure.Services;

public sealed class CurrentUserService(IHttpContextAccessor httpContextAccessor) : ICurrentUserService
{
    public string GetCurrentIdentifier()
    {
        var user = httpContextAccessor.HttpContext?.User;

        if (user?.Identity?.IsAuthenticated != true)
        {
            return "system";
        }

        return user.FindFirstValue(ClaimTypes.Email)
            ?? user.FindFirstValue(ClaimTypes.Name)
            ?? user.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? "system";
    }
}
