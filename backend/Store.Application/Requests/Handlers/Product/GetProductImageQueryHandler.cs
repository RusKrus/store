
using Store.Application.Interfaces.FileStorage;
using Store.Application.Requests.Queries.Product;

namespace Store.Application.Requests.Handlers.Product;

public class GetProductImageQueryHandler(IFileStorage fileStorage)
{
    public async Task<GetImageResponse?> HandleAsync(GetProductImageRequest query, CancellationToken cancellationToken)
    {

      return await fileStorage.GetAsync(query.bucketName, query.ImageKey, cancellationToken);
    }
}