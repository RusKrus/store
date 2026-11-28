using Application.Commands;
using Application.Handlers;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Store.API.Contracts.Requests.Common;
using Store.API.Contracts.Requests.Product;
using Store.API.Contracts.Response;
using Store.API.Contracts.Response.Product;
using Store.API.Extensions;
using Store.Application.Requests.Commands.Product;
using Store.Application.Requests.Handlers.Product;
using Store.Domain.Enums;

namespace Store.Api.Controllers;

/// <summary>
///     General actions under products in store
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class ProductController(
    IMapper mapper,
    GetPaginatedProductsHandler getPaginatedProductsHandler,
    GetProductByIdHandler getProductByIdHandler,
    DeleteProductHandler deleteProductHandler,
    CreateProductHandler createProductRequestHandler,
    UpdateProductHandler updateProductHandler,
    GetCategoriesHandler getCategoriesHandler) : ControllerBase
{
    private const long MaxImageBytes = 5 * 1024 * 1024; // 5MB


    /// <summary>
    ///     Returns all available products in store, paginated
    /// </summary>
    /// <param name="request"></param>
    /// <param name="searchString"></param>
    /// <returns></returns>
    [HttpGet]
    public async Task<PaginationResponse<ProductResponse>> GetProducts(
        PaginationRequest request,
        string? searchString,
        CancellationToken ct)
    {
        var paginationOptions = request.ToOptions();
        var query = new GetPaginatedProductsQuery(paginationOptions, searchString);
        var result = await getPaginatedProductsHandler.Handle(query, ct);
        var response = mapper.Map<PaginationResponse<ProductResponse>>(result);
        return response;
    }

    /// <summary>
    ///     Returns specified product
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    [HttpGet("{id:int}")]
    public async Task<ActionResult<ProductResponse>> GetProductById(int id, CancellationToken ct)
    {
        var result = await getProductByIdHandler.Handle(id, ct);
        if (result == null)
        {
            return NotFound();
        }

        var response = mapper.Map<ProductResponse>(result);
        return Ok(response);
    }

    /// <summary>
    ///     Delete specified product
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    [Authorize]
    [HttpDelete("{id:int}")]
    public async Task<ActionResult> DeleteProductById(int id,  CancellationToken ct)
    {
        await deleteProductHandler.Handle(id, ct);
        return NoContent();
    }

    /// <summary>
    ///     Adds product to the list of products
    /// </summary>
    /// <param name="productToCreate"></param>
    /// <returns></returns>
    [HttpPost]
    [Authorize]
    public async Task<ActionResult<int>> CreateProductAsync(
        [FromBody] CreateProductRequest productToCreate,
        CancellationToken ct)
    {
        var createProductCommand = mapper.Map<CreateProductCommand>(productToCreate);

        var id = await createProductRequestHandler.Handle(createProductCommand, ct);
        return CreatedAtAction(nameof(GetProductById), new { id }, new { id });
    }

    /// <summary>
    ///     Updates selected product
    /// </summary>
    /// <param name="newProductData"></param>
    /// <param name="id"></param>
    /// <returns></returns>
    [HttpPut("{id:int}")]
    [Authorize]
    public async Task<ActionResult<ProductResponse>> UpdateProduct(
        [FromBody] UpdateProductRequest newProductData,
        [FromRoute] int id,
        CancellationToken ct)
    {
        var command = new UpdateProductCommand(
            id,
            newProductData.Name,
            newProductData.Description,
            newProductData.Specs,
            newProductData.Details,
            newProductData.Price,
            newProductData.Quantity,
            newProductData.Category
        );
        var result = await updateProductHandler.Handle(command, ct);
        var response = mapper.Map<ProductResponse>(result);
        return response;
    }

    [HttpGet("categories")]
    public async Task<ActionResult<List<ProductCategory>>> GetProductCategories([FromQuery] bool? showAll, CancellationToken ct)
    {
        return await getCategoriesHandler.Handle(showAll, ct);
    }
}