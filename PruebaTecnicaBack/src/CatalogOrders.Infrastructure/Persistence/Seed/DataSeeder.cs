namespace CatalogOrders.Infrastructure.Persistence.Seed;

using CatalogOrders.Domain.Entities;
using Microsoft.EntityFrameworkCore;

public static class DataSeeder
{
    public static async Task SeedAsync(AppDbContext context)
    {
        if (await context.Users.AnyAsync()) return;

        // Usuarios
        var adminId = Guid.NewGuid();
        var opId = Guid.NewGuid();

        var users = new List<User>
        {
            new()
            {
                Id           = adminId,
                Email        = "admin@catalogorders.com",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin123!"),
                Role         = UserRole.Admin,
                IsActive     = true,
                CreatedAt    = DateTime.UtcNow,
                CreatedBy    = "seed"
            },
            new()
            {
                Id           = opId,
                Email        = "operator@catalogorders.com",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("Op123!"),
                Role         = UserRole.Operator,
                IsActive     = true,
                CreatedAt    = DateTime.UtcNow,
                CreatedBy    = "seed"
            }
        };

        // Categorías
        var catElectroId = Guid.NewGuid();
        var catRopaId = Guid.NewGuid();

        var categories = new List<Category>
        {
            new()
            {
                Id        = catElectroId,
                Name      = "Electrónica",
                IsActive  = true,
                CreatedAt = DateTime.UtcNow,
                CreatedBy = "seed"
            },
            new()
            {
                Id        = catRopaId,
                Name      = "Ropa",
                IsActive  = true,
                CreatedAt = DateTime.UtcNow,
                CreatedBy = "seed"
            }
        };

        // Productos
        var products = new List<Product>
        {
            new()
            {
                Id          = Guid.NewGuid(),
                Name        = "Laptop Pro 15",
                Description = "Laptop de alto rendimiento",
                Price       = 2500.00m,
                Stock       = 10,
                CategoryId  = catElectroId,
                IsActive    = true,
                CreatedAt   = DateTime.UtcNow,
                CreatedBy   = "seed"
            },
            new()
            {
                Id          = Guid.NewGuid(),
                Name        = "Mouse Inalámbrico",
                Description = "Mouse ergonómico inalámbrico",
                Price       = 45.00m,
                Stock       = 50,
                CategoryId  = catElectroId,
                IsActive    = true,
                CreatedAt   = DateTime.UtcNow,
                CreatedBy   = "seed"
            },
            new()
            {
                Id          = Guid.NewGuid(),
                Name        = "Polo Casual",
                Description = "Polo 100% algodón",
                Price       = 35.00m,
                Stock       = 100,
                CategoryId  = catRopaId,
                IsActive    = true,
                CreatedAt   = DateTime.UtcNow,
                CreatedBy   = "seed"
            }
        };

        await context.Users.AddRangeAsync(users);
        await context.Categories.AddRangeAsync(categories);
        await context.Products.AddRangeAsync(products);
        await context.SaveChangesAsync();
    }
}