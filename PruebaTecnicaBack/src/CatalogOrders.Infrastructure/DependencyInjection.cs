namespace CatalogOrders.Infrastructure;

using CatalogOrders.Domain.Interfaces.Repositories;
using CatalogOrders.Infrastructure.Persistence;
using CatalogOrders.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // DbContext
        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(
                configuration.GetConnectionString("DefaultConnection")));

        //services.AddHttpContextAccessor();

        // Repositorios
        services.AddScoped<ICategoryRepository, CategoryRepository>();
        services.AddScoped<IProductRepository, ProductRepository>();
        services.AddScoped<IOrderRepository, OrderRepository>();
        services.AddScoped<IUserRepository, UserRepository>();

        // Unit of Work
        //services.AddScoped<IUnitOfWork, UnitOfWork>();

        return services;
    }
}