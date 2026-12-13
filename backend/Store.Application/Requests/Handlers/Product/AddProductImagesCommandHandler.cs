using Application.Common.Errors;
using Store.Application.Interfaces;
using Store.Application.Interfaces.FileStorage;
using Store.Application.Interfaces.Repositories;
using Store.Application.Requests.Commands.Product;
using Store.Domain.Models;

namespace Store.Application.Requests.Handlers.Product;

public class AddProductImagesCommandHandler(
    IProductRepository productRepository,
    IUnitOfWork unitOfWork,
    IFileStorage fileStorage)
{
    private const long MaxImageBytes = 5 * 1024 * 1024; // 5MB
    private const int MinLenghtBytes = 8; // min length to recognize png header
    private static readonly byte[] PngByteSequence = [ 137, 80, 78, 71, 13, 10, 26, 10 ];
    private static readonly byte[] JpgByteSequence = [ 255, 216, 255 ];

    public async Task<List<string>> HandleAsync(AddProductImagesCommand command, CancellationToken cancellationToken)
    {
        var imagesList = new List<(Stream, Guid guid, string, string)>();
        var requestedProduct = await productRepository.GetByIdAsync(command.ProductId, cancellationToken);
        if (requestedProduct is null) throw new NotFoundException($"Product with id {command.ProductId} does not exist");

        foreach (var (imageStreamData, index) in command.ImagesStreams.Select((data, index) => (data, index)))
        {
            if (imageStreamData.Length > MaxImageBytes) throw new ValidationException($"Image #{index} is larger than 5MB");
            if (imageStreamData.Length < MinLenghtBytes) throw new ValidationException($"Image #{index} is too small");
            var header = new byte[PngByteSequence.Length];

            var stream = imageStreamData.ImageStream;
            await stream.ReadExactlyAsync(header.AsMemory(), cancellationToken);
            stream.Position = 0;

            string extension;
            string contentType;

            if (header.AsSpan().SequenceEqual(PngByteSequence))
            {
                extension = "png";
                contentType = "image/png";
            }
            else if (header.AsSpan(0, 3).SequenceEqual(JpgByteSequence))
            {
                extension = "jpg";
                contentType = "image/jpg";
            }
            else
            {
                throw new ValidationException($"Image #{index} should be either of .jpg or .png types");
            }

            var guid = Guid.NewGuid();
            imagesList.Add((stream, guid, $"{guid:N}.{extension}", contentType));
        }

        var addedProductImages = new List<ImageDescription>();
        
        foreach(var (imageStream, guid, imageKey, imageType) in imagesList)
        {
            await fileStorage.UploadAsync(command.BucketName, imageKey, imageStream, imageType, cancellationToken);
            addedProductImages.Add(new ImageDescription(guid, imageKey));
        }

        requestedProduct.SetImagesKeys(addedProductImages);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return addedProductImages.Select(pi => pi.ImageKey).ToList();
    }
}