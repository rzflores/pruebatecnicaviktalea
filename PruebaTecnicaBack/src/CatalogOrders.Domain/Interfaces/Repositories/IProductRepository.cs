namespace CatalogOrders.Domain.Interfaces.Repositories;

using CatalogOrders.Domain.Common;
using CatalogOrders.Domain.Entities;

public interface IProductRepository
{
    Task<PagedResult<Product>> GetAllAsync(
        int page,
        int pageSize,
        string? nameFilter = null,
        Guid? categoryId = null,
        bool? isActive = null);
    Task<Product?> GetByIdAsync(Guid id);
    Task<List<Product>> GetByIdsAsync(List<Guid> ids);
    Task AddAsync(Product product);
    void Update(Product product);
    Task<bool> ExistsAsync(Guid id);
    Task SaveChangesAsync();
}