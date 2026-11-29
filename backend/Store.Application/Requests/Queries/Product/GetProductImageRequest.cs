namespace Store.Application.Requests.Queries.Product;

public record GetProductImageRequest(string ImageKey, string bucketName);