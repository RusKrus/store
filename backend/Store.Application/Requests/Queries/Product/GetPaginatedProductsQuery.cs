using Application.Common.PaginationOptions;

namespace Store.Application.Requests.Queries.Product;

public record GetPaginatedProductsQuery(PaginationOptions options, string? searchString);