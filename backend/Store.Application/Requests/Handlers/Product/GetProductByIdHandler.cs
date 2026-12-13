using Store.Application.Interfaces.Repositories;

namespace Store.Application.Requests.Handlers.Product;

public class GetProductByIdHandler(IProductRepository repository)
{
    public async Task<Domain.Models.Product?> Handle(int id, CancellationToken ct)
    {
        return await repository.GetByIdAsync(id, ct);
    }
}