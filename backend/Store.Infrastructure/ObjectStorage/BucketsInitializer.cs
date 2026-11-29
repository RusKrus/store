using System.Net;
using Amazon.S3;
using Amazon.S3.Model;
using Microsoft.Extensions.Options;

namespace Store.Infrastructure.ObjectStorage;

public class BucketsInitializer(IAmazonS3 client, IOptions<ObjectStorageOptions> options)
{
    public async Task EnsureBucketsAsync(CancellationToken ct = default)
    {
        var productBucketName = options.Value.ProductBucket;

        try
        {
            await client.HeadBucketAsync(new HeadBucketRequest { BucketName = productBucketName }, ct);
        }
        catch (AmazonS3Exception exception) when (exception.StatusCode == HttpStatusCode.NotFound)
        {
            await client.PutBucketAsync(new PutBucketRequest { BucketName = productBucketName }, ct);
        }
    }
}