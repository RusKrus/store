using Application.Common.PaginationResult;
using Store.Application.Interfaces.Repositories;
using Store.Application.Requests.Queries.Product;

namespace Store.Application.Requests.Handlers.Product;

public class GetPaginatedProductsHandler(IProductRepository productRepository)
{
    public async Task<PaginationResult<Domain.Models.Product>> Handle(GetPaginatedProductsQuery query, CancellationToken ct)
    {
        return await productRepository.GetPaginatedListAsync(query.options, query.searchString, ct);
    }
}