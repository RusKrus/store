namespace Store.Application.Requests.Commands.Product;

public record AddProductImagesCommand(List<ImageStreamData> ImagesStreams, int ProductId, string BucketName);

public record ImageStreamData(Stream ImageStream, long Length);