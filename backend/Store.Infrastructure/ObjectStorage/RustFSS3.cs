using System.Net;
using Amazon.S3;
using Amazon.S3.Model;
using Store.Application.Interfaces.FileStorage;

namespace Store.Infrastructure.ObjectStorage;

public sealed class RustFSS3(IAmazonS3 client) : IFileStorage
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

    public async Task<GetImageResponse?> GetAsync(string bucketName, string key, CancellationToken ct)
    {
        try
        {
            var response = await client.GetObjectAsync(bucketName, key, ct);
            return new GetImageResponse(response.ResponseStream, response.Headers.ContentType, response);
        }
        catch (AmazonS3Exception e)
        {
            if (e.StatusCode == HttpStatusCode.NotFound)
            {
                return null;
            }
            else
            {
                throw;
            }
        }
    }
}