namespace CatalogOrders.Infrastructure.Repositories;

using CatalogOrders.Domain.Common;
using CatalogOrders.Domain.Entities;
using CatalogOrders.Domain.Interfaces.Repositories;
using CatalogOrders.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class ProductRepository : IProductRepository
{
    private readonly AppDbContext _context;

    public ProductRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<PagedResult<Product>> GetAllAsync(
        int page,
        int pageSize,
        string? nameFilter = null,
        Guid? categoryId = null,
        bool? isActive = null)
    {
        var query = _context.Products
            .Include(p => p.Category)
            .AsNoTracking();

        if (!string.IsNullOrWhiteSpace(nameFilter))
            query = query.Where(p => p.Name.Contains(nameFilter));

        if (categoryId.HasValue)
            query = query.Where(p => p.CategoryId == categoryId.Value);

        if (isActive.HasValue)
            query = query.Where(p => p.IsActive == isActive.Value);

        var totalCount = await query.CountAsync();

        var items = await query
            .OrderBy(p => p.Name)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return new PagedResult<Product>
        {
            Items = items,
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize
        };
    }

    public async Task<Product?> GetByIdAsync(Guid id) =>
        await _context.Products
            .Include(p => p.Category)
            .FirstOrDefaultAsync(p => p.Id == id);

    public async Task<List<Product>> GetByIdsAsync(List<Guid> ids) =>
        await _context.Products
            .Where(p => ids.Contains(p.Id))
            .ToListAsync();

    public async Task AddAsync(Product product) =>
        await _context.Products.AddAsync(product);

    public void Update(Product product) =>
        _context.Products.Update(product);

    public async Task<bool> ExistsAsync(Guid id) =>
        await _context.Products.AnyAsync(p => p.Id == id);


    public async Task SaveChangesAsync() =>
      await _context.SaveChangesAsync();
}