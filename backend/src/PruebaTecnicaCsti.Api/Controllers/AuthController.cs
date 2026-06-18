using MediatR;
using Microsoft.AspNetCore.Mvc;
using PruebaTecnicaCsti.Api.Common.Models;
using PruebaTecnicaCsti.Application.Features.Auth.Commands;
using PruebaTecnicaCsti.Application.Features.Auth.Responses;

namespace PruebaTecnicaCsti.Api.Controllers;

/// <summary>
/// Provides authentication operations for obtaining a JWT token.
/// </summary>
[ApiController]
[Route("api/auth")]
public sealed class AuthController(ISender sender) : ControllerBase
{
    /// <summary>
    /// Authenticates a user with email and password and returns a JWT token.
    /// </summary>
    /// <param name="command">Credentials required to authenticate the user.</param>
    /// <param name="cancellationToken">Cancellation token for the current request.</param>
    /// <returns>An authenticated session payload with the generated JWT token.</returns>
    [HttpPost("login")]
    [ProducesResponseType(typeof(ApiEnvelope<LoginResponse, object?>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiEnvelope<object?, object?>), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Login([FromBody] LoginCommand command, CancellationToken cancellationToken)
    {
        HttpContext.SetResponseMessage("Login completed successfully.");
        var response = await sender.Send(command, cancellationToken);
        return Ok(response);
    }
}
