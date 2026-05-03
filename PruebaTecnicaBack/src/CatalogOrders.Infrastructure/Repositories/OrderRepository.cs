namespace CatalogOrders.Infrastructure.Repositories;

using CatalogOrders.Domain.Common;
using CatalogOrders.Domain.Entities;
using CatalogOrders.Domain.Interfaces.Repositories;
using CatalogOrders.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class OrderRepository : IOrderRepository
{
    private readonly AppDbContext _context;

    public OrderRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<PagedResult<Order>> GetAllAsync(int page, int pageSize, string? status = null)
    {
        var query = _context.Orders.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(status))
            query = query.Where(o => o.Status == status);

        var totalCount = await query.CountAsync();

        var items = await query
            .OrderByDescending(o => o.OrderDate)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return new PagedResult<Order>
        {
            Items = items,
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize
        };
    }

    public async Task<Order?> GetByIdWithItemsAsync(Guid id) =>
        await _context.Orders
            .Include(o => o.Items)
                .ThenInclude(i => i.Product)
            .FirstOrDefaultAsync(o => o.Id == id);

    public async Task AddAsync(Order order) =>
        await _context.Orders.AddAsync(order);


    public async Task SaveChangesAsync() =>
      await _context.SaveChangesAsync();
}