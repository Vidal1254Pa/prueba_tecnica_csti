using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PruebaTecnicaCsti.Api.Common.Models;
using PruebaTecnicaCsti.Application.Features.Users.Commands;
using PruebaTecnicaCsti.Application.Features.Users.Dtos;
using PruebaTecnicaCsti.Application.Features.Users.Queries;

namespace PruebaTecnicaCsti.Api.Controllers;

/// <summary>
/// Exposes CRUD operations for users.
/// </summary>
[ApiController]
[Authorize]
[Route("api/users")]
public sealed class UsersController(ISender sender) : ControllerBase
{
    /// <summary>
    /// Retrieves a paginated list of active users.
    /// </summary>
    /// <param name="page">Page number starting at 1.</param>
    /// <param name="limit">Maximum number of records returned per page.</param>
    /// <param name="search">Optional term used to filter users by email.</param>
    /// <param name="cancellationToken">Cancellation token for the current request.</param>
    /// <returns>A paginated list of users.</returns>
    [HttpGet]
    [ProducesResponseType(typeof(ApiEnvelope<IReadOnlyCollection<UserDto>, PaginationMeta>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetPaged(
        [FromQuery(Name = "page")] int page = 1,
        [FromQuery(Name = "limit")] int limit = 10,
        [FromQuery(Name = "search")] string? search = null,
        CancellationToken cancellationToken = default)
    {
        var response = await sender.Send(new GetUsersQuery(page, limit, search), cancellationToken);
        HttpContext.SetResponseMessage("Users retrieved successfully.");
        HttpContext.SetPaginationMeta(response);
        return Ok(response.Items);
    }

    /// <summary>
    /// Retrieves a single active user by identifier.
    /// </summary>
    /// <param name="id">User unique identifier.</param>
    /// <param name="cancellationToken">Cancellation token for the current request.</param>
    /// <returns>The requested user.</returns>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(ApiEnvelope<UserDto, object?>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiEnvelope<object?, object?>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var response = await sender.Send(new GetUserByIdQuery(id), cancellationToken);

        if (response is null)
        {
            HttpContext.SetResponseMessage("User was not found.");
            HttpContext.SetError("user_not_found");
            return NotFound();
        }

        HttpContext.SetResponseMessage("User retrieved successfully.");
        return Ok(response);
    }

    /// <summary>
    /// Creates a new user.
    /// </summary>
    /// <param name="command">User payload used to create a new resource.</param>
    /// <param name="cancellationToken">Cancellation token for the current request.</param>
    /// <returns>The newly created user.</returns>
    [HttpPost]
    [ProducesResponseType(typeof(ApiEnvelope<UserDto, object?>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiEnvelope<object?, object?>), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Create([FromBody] CreateUserCommand command, CancellationToken cancellationToken)
    {
        HttpContext.SetResponseMessage("User created successfully.");
        var response = await sender.Send(command, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = response.Id }, response);
    }

    /// <summary>
    /// Updates an existing user.
    /// </summary>
    /// <param name="id">User unique identifier.</param>
    /// <param name="command">User payload with updated values.</param>
    /// <param name="cancellationToken">Cancellation token for the current request.</param>
    /// <returns>The updated user.</returns>
    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(ApiEnvelope<UserDto, object?>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiEnvelope<object?, object?>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiEnvelope<object?, object?>), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateUserCommand command, CancellationToken cancellationToken)
    {
        HttpContext.SetResponseMessage("User updated successfully.");
        var response = await sender.Send(command with { Id = id }, cancellationToken);
        return Ok(response);
    }

    /// <summary>
    /// Performs a logical delete by marking the user as inactive.
    /// </summary>
    /// <param name="id">User unique identifier.</param>
    /// <param name="cancellationToken">Cancellation token for the current request.</param>
    /// <returns>The identifier of the logically deleted user.</returns>
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(typeof(ApiEnvelope<object, object?>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiEnvelope<object?, object?>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        HttpContext.SetResponseMessage("User deleted successfully.");
        await sender.Send(new DeleteUserCommand(id), cancellationToken);
        return Ok(new { id });
    }
}
