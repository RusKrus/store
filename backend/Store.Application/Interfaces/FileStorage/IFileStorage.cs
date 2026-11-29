namespace Store.Application.Interfaces.FileStorage;

public interface IFileStorage
{
    Task UploadAsync(string bucketName, string key, Stream content, string contentType, CancellationToken ct);
    Task<GetImageResponse?> GetAsync(string bucketName, string key, CancellationToken ct);
}

public record GetImageResponse(Stream ImageStream, string ContentType, IDisposable StreamOwner);