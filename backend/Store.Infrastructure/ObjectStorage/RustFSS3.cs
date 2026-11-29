using Amazon.S3;
using Amazon.S3.Model;
using Store.Application.Interfaces.FileStorage;

namespace Store.Infrastructure.ObjectStorage;

public class RustFSS3(IAmazonS3 client) : IFileStorage
{
    public async Task UploadAsync(string bucketName, string key, Stream content, string contentType, CancellationToken ct)
    {
        await client.PutObjectAsync(new PutObjectRequest
        {
            BucketName = bucketName,
            Key = key,
            InputStream = content,
            ContentType = contentType,
            AutoCloseStream = false,
            UseChunkEncoding = false
        }, ct);
    }
}