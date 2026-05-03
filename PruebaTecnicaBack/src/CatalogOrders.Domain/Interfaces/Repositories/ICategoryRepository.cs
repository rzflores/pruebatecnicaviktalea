namespace CatalogOrders.Domain.Interfaces.Repositories;

using CatalogOrders.Domain.Common;
using CatalogOrders.Domain.Entities;

public interface ICategoryRepository
{
    Task<PagedResult<Category>> GetAllAsync(int page, int pageSize);
    Task<Category?> GetByIdAsync(Guid id);
    Task<bool> HasActiveProductsAsync(Guid categoryId);
    Task AddAsync(Category category);
    void Update(Category category);
    Task<bool> ExistsAsync(Guid id);
    Task SaveChangesAsync();
}