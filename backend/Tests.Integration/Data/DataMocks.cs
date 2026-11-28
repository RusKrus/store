using System.Text.Json;
using Store.Domain.Enums;
using Store.Domain.Models;

namespace Tests.Integration.Data;

public static class MockData
{
    public sealed class AddUserData(string firstName, string lastName, string email, string password, UserRole role)
    {
        public string FirstName { get; set; } = firstName;
        public string LastName { get; set; } = lastName;
        public string Email { get; set; } = email;
        public string Password { get; set; } = password;
        public UserRole Role { get; set; } = role;

    
        public string FullName => $"{FirstName} {LastName}";
    }

    public sealed class AddProductData(
        string name,
        string description,
        decimal price,
        int quantity,
        ProductCategory category,
        ProductSpecGroup[]? specs,
        string? details,
        int? id)
    {
        public int? Id { get; private set; } = id;
        public string Name { get; private set; } = name;
        public string Description { get; private set; } = description;
        public string Details { get; private set; } = details ?? "";
        public ProductSpecGroup[] Specs { get; private set; } = specs ?? [];
        public decimal Price { get; private set; } = price;
        public int Quantity { get; private set; } = quantity;
        public ProductCategory Category { get; private set; } = category;
    }
}