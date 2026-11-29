namespace Store.Application.Interfaces.FileStorage;

public interface IFileStorage
{
    Task UploadAsync(string bucketName, string key, Stream content, string contentType, CancellationToken ct);
}