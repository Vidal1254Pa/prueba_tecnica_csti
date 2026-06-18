using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PruebaTecnicaCsti.Api.Common.Models;
using PruebaTecnicaCsti.Application.Common.Models;
using PruebaTecnicaCsti.Application.Features.Products.Commands;
using PruebaTecnicaCsti.Application.Features.Products.Dtos;
using PruebaTecnicaCsti.Application.Features.Products.Queries;

namespace PruebaTecnicaCsti.Api.Controllers;

/// <summary>
/// Exposes CRUD operations for products.
/// </summary>
[ApiController]
[Authorize]
[Route("api/products")]
public sealed class ProductsController(ISender sender) : ControllerBase
{
    /// <summary>
    /// Retrieves a paginated list of active products.
    /// </summary>
    /// <param name="page">Page number starting at 1.</param>
    /// <param name="limit">Maximum number of records returned per page.</param>
    /// <param name="search">Optional term used to filter products by name.</param>
    /// <param name="cancellationToken">Cancellation token for the current request.</param>
    /// <returns>A paginated list of products.</returns>
    [HttpGet]
    [ProducesResponseType(typeof(ApiEnvelope<IReadOnlyCollection<ProductDto>, PaginationMeta>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetPaged(
        [FromQuery(Name = "page")] int page = 1,
        [FromQuery(Name = "limit")] int limit = 10,
        [FromQuery(Name = "search")] string? search = null,
        CancellationToken cancellationToken = default)
    {
        var response = await sender.Send(new GetProductsQuery(page, limit, search), cancellationToken);
        HttpContext.SetResponseMessage("Products retrieved successfully.");
        HttpContext.SetPaginationMeta(response);
        return Ok(response.Items);
    }

    /// <summary>
    /// Retrieves a single active product by identifier.
    /// </summary>
    /// <param name="id">Product unique identifier.</param>
    /// <param name="cancellationToken">Cancellation token for the current request.</param>
    /// <returns>The requested product.</returns>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(ApiEnvelope<ProductDto, object?>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiEnvelope<object?, object?>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var response = await sender.Send(new GetProductByIdQuery(id), cancellationToken);

        if (response is null)
        {
            HttpContext.SetResponseMessage("Product was not found.");
            HttpContext.SetError("product_not_found");
            return NotFound();
        }

        HttpContext.SetResponseMessage("Product retrieved successfully.");
        return Ok(response);
    }

    /// <summary>
    /// Creates a new product.
    /// </summary>
    /// <param name="command">Product payload used to create a new resource.</param>
    /// <param name="cancellationToken">Cancellation token for the current request.</param>
    /// <returns>The newly created product.</returns>
    [HttpPost]
    [ProducesResponseType(typeof(ApiEnvelope<ProductDto, object?>), StatusCodes.Status201Created)]
    public async Task<IActionResult> Create([FromBody] CreateProductCommand command, CancellationToken cancellationToken)
    {
        HttpContext.SetResponseMessage("Product created successfully.");
        var response = await sender.Send(command, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = response.Id }, response);
    }

    /// <summary>
    /// Updates an existing product.
    /// </summary>
    /// <param name="id">Product unique identifier.</param>
    /// <param name="command">Product payload with updated values.</param>
    /// <param name="cancellationToken">Cancellation token for the current request.</param>
    /// <returns>The updated product.</returns>
    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(ApiEnvelope<ProductDto, object?>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiEnvelope<object?, object?>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateProductCommand command, CancellationToken cancellationToken)
    {
        HttpContext.SetResponseMessage("Product updated successfully.");
        var response = await sender.Send(command with { Id = id }, cancellationToken);
        return Ok(response);
    }

    /// <summary>
    /// Performs a logical delete by marking the product as inactive.
    /// </summary>
    /// <param name="id">Product unique identifier.</param>
    /// <param name="cancellationToken">Cancellation token for the current request.</param>
    /// <returns>The identifier of the logically deleted product.</returns>
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(typeof(ApiEnvelope<object, object?>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiEnvelope<object?, object?>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        HttpContext.SetResponseMessage("Product deleted successfully.");
        await sender.Send(new DeleteProductCommand(id), cancellationToken);
        return Ok(new { id });
    }
}
