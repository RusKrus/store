using Amazon.S3;
using Application.Commands;
using Application.Handlers;
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Store.API.Contracts.Requests.Common;
using Store.API.Contracts.Requests.Product;
using Store.API.Contracts.Response;
using Store.API.Contracts.Response.Product;
using Store.API.Extensions;
using Store.Application.Requests.Commands.Product;
using Store.Application.Requests.Handlers.Product;
using Store.Application.Requests.Queries.Product;
using Store.Domain.Enums;
using Store.Infrastructure.ObjectStorage;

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
    GetCategoriesHandler getCategoriesHandler,
    AddProductImagesCommandHandler addProductImagesCommandHandler,
    GetProductImageQueryHandler getProductImageRequestHandler) : ControllerBase
{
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
    /// <param name="ct"></param>  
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
            newProductData.Price,
            newProductData.Quantity,
            newProductData.Category
        );
        var result = await updateProductHandler.Handle(command, ct);
        var response = mapper.Map<ProductResponse>(result);
        return response;
    }

    /// <summary>
    ///
    /// </summary>
    /// <param name="showAll"></param>
    /// <param name="ct"></param>
    /// <returns></returns>
    [HttpGet("categories")]
    public async Task<ActionResult<List<ProductCategory>>> GetProductCategories([FromQuery] bool? showAll, CancellationToken ct)
    {
        return await getCategoriesHandler.Handle(showAll, ct);
    }

    /// <summary>
    ///     Upload product's images
    /// </summary>
    /// <param name="id"></param>
    /// <param name="images"></param>
    /// <param name="options"></param>
    /// <param name="ct"></param>
    /// <returns></returns>
    [Authorize(Roles = $"{nameof(UserRole.Admin)},{nameof(UserRole.SuperAdmin)}")]
    [HttpPut("{id:int}/images")]
    [Consumes("multipart/form-data")]
    public async Task<ActionResult> UploadProductImages(
        [FromRoute] int id,
        [FromForm] List<IFormFile> images,
        [FromServices] IOptions<ObjectStorageOptions> options,
        CancellationToken ct
    )
    {
        var uploadedFilesStreams = new List<ImageStreamData>();
        try
        {
            foreach (var image in images)
            {
                uploadedFilesStreams.Add(new ImageStreamData(
                    image.OpenReadStream(),
                    image.Length));
            }

            var command = new AddProductImagesCommand(uploadedFilesStreams, id, options.Value.ProductBucket);
            var imageKeysList = await addProductImagesCommandHandler.HandleAsync(command, ct);
            return Ok(imageKeysList);
        }
        finally
        {
            foreach (var imageStreamData in uploadedFilesStreams)
            {
                await imageStreamData.ImageStream.DisposeAsync();
            }
        }
    }

    /// <summary>
    ///     Get product image by key
    /// </summary>
    /// <param name="imageKey"></param>
    /// <param name="options"></param>
    /// <param name="ct"></param>
    /// <returns></returns>
    [HttpGet("image/{imageKey}")]
    [ResponseCache(NoStore = true)]
    public async Task<ActionResult> GetProductImage(
        [FromRoute] string imageKey,
        [FromServices] IOptions<ObjectStorageOptions> options,
        CancellationToken ct)
    {
        var query = new GetProductImageRequest(imageKey, options.Value.ProductBucket);
        var image = await getProductImageRequestHandler.HandleAsync(query, ct);
        if (image is null) return NotFound();

        Response.RegisterForDispose(image.StreamOwner);
        return File(image.ImageStream, image.ContentType);
    }
}