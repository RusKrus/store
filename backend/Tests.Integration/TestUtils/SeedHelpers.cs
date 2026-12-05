using Store.Domain.Enums;
using Store.Domain.Models;
using Store.Infrastructure.Persistence;
using Tests.Integration.Data;

namespace Tests.Integration.TestUtils;

public static class SeedHelpers
{
    public const string MockPngBase64 = "iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAIAAACQd1PeAAAADElEQVR4nGP4z8AAAAMBAQDJ/pLvAAAAAElFTkSuQmCC";

    public const string MockJpegBase64 =
        "/9j/4AAQSkZJRgABAQEAYABgAAD/2wBDAAgGBgcGBQgHBwcJCQgKDBQNDAsLDBkSEw8UHRofHh0aHBwgJC4nICIsIxwcKDcpLDAxNDQ0Hyc5PTgyPC4zNDL/wAALCAABAAEBAREA/8QAFAABAAAAAAAAAAAAAAAAAAAACf/EABQQAQAAAAAAAAAAAAAAAAAAAAD/2gAIAQEAAD8AVN//2Q==";

    public const string MockGifBase64 = "R0lGODlhAQABAIAAAAAAAP///yH5BAEAAAAALAAAAAABAAEAAAIBRAA7";

    public static async Task<User> AddUserAsync(StoreContext context, MockData.AddUserData data)
    {
        var hashedPassword = BCrypt.Net.BCrypt.HashPassword(data.Password);
        var newUser = new User(data.FirstName, data.LastName, data.Email, hashedPassword, data.Role);
        await context.Users.AddAsync(newUser);
        return newUser;
    }
    
    public static async Task<User> AddUserAsync(
        StoreContext context,
        string firstName,
        string lastName,
        string email,
        string password,
        UserRole role = UserRole.Admin)
    {
        var hashedPassword = BCrypt.Net.BCrypt.HashPassword(password);
        var newUser = new User(firstName, lastName, email, hashedPassword, role);
        await context.Users.AddAsync(newUser);
        return newUser;
    }

    public static async Task CreateProductAsync(StoreContext context, MockData.AddProductData productToAdd)
    {
        Product product;
        if (productToAdd.Id is not null)
        {
            product = new Product(
                name: productToAdd.Name,
                description: productToAdd.Description,
                price: productToAdd.Price,
                quantity: productToAdd.Quantity,
                category: productToAdd.Category,
                specs: productToAdd.Specs)
            {
                Id = productToAdd.Id.Value
            };
        }
        else {
            product = new Product(
                name: productToAdd.Name,
                description: productToAdd.Description,
                price: productToAdd.Price,
                quantity: productToAdd.Quantity,
                category: productToAdd.Category,
                specs: productToAdd.Specs);
        }
        
        await context.Products.AddAsync(product);
    }

    public static async Task CreateProductAsync(
        StoreContext context,
        string name,
        string description,
        ProductSpecGroup[] specs,
        decimal price,
        int quantity,
        ProductCategory category,
        int? id = null)
    {

        Product product;

        if (id is not null) product = new Product(
            name,
            description,
            specs,
            price,
            quantity,
            category) { Id = id.Value };
        else product = new Product(
            name,
            description,
            specs,
            price,
            quantity,
            category);
        
        await context.Products.AddAsync(product);
    }

    public static void CreateCartItem(StoreContext context, int userId, int productId, int quantity)
    {
        var cart = new Cart(userId);
        cart.AddProduct(productId, quantity);
        context.Carts.Add(cart);
    }

    public static void AddMediaToFs(byte[] media)
    {

    }
}