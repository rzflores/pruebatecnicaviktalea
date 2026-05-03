namespace CatalogOrders.Domain.Interfaces.Repositories;

using CatalogOrders.Domain.Common;
using CatalogOrders.Domain.Entities;

public interface IOrderRepository
{
    Task<PagedResult<Order>> GetAllAsync(int page, int pageSize, string? status = null);
    Task<Order?> GetByIdWithItemsAsync(Guid id);
    Task AddAsync(Order order);
    Task SaveChangesAsync();
}