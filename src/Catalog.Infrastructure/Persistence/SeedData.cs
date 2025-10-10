using Catalog.Domain.Entities;
using Catalog.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace Catalog.Infrastructure.Persistence;

public static class SeedData
{
    public static void Initialize(CatalogDbContext context)
    {
        // Look for any data.
        if (context.Categories.Any() || context.Products.Any())
        {
            return;   // DB has been seeded
        }

        // Seed Categories
        var electronics = new Category { Id = Guid.NewGuid(), Name = "Electronics", Slug = "electronics", Description = "Gadgets and devices", DisplayOrder = 1, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow, IsActive = true };
        var books = new Category { Id = Guid.NewGuid(), Name = "Books", Slug = "books", Description = "Paperback and hardcovers", DisplayOrder = 2, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow, IsActive = true };
        context.Categories.AddRange(electronics, books);

        // Seed Products
        var laptop = new Product
        {
            Id = Guid.NewGuid(),
            Name = "Super-Fast Laptop",
            Sku = "SFL-001",
            Slug = "super-fast-laptop",
            ShortDescription = "A very fast laptop.",
            Price = 1299.99m,
            Currency = "USD",
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        var sciFiBook = new Product
        {
            Id = Guid.NewGuid(),
            Name = "The Last Robot",
            Sku = "TLR-B01",
            Slug = "the-last-robot",
            ShortDescription = "A sci-fi novel.",
            Price = 14.99m,
            Currency = "USD",
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };
        context.Products.AddRange(laptop, sciFiBook);

        // Seed Product-Category relationships
        context.ProductCategories.AddRange(
            new ProductCategory { ProductId = laptop.Id, CategoryId = electronics.Id },
            new ProductCategory { ProductId = sciFiBook.Id, CategoryId = books.Id }
        );

        // Seed AppSettings
        var settings = new[]
        {
            new AppSetting { Key = "Site.Name", Value = "Awesome Catalog", ValueType = SettingValueType.String, UpdatedAt = DateTime.UtcNow },
            new AppSetting { Key = "Maintenance.Mode", Value = "false", ValueType = SettingValueType.Bool, UpdatedAt = DateTime.UtcNow },
            new AppSetting { Key = "Pagination.DefaultPageSize", Value = "10", ValueType = SettingValueType.Number, UpdatedAt = DateTime.UtcNow }
        };
        context.AppSettings.AddRange(settings);

        context.SaveChanges();
    }
}