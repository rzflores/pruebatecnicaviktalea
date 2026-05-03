namespace CatalogOrders.Infrastructure.Repositories;

using CatalogOrders.Domain.Common;
using CatalogOrders.Domain.Entities;
using CatalogOrders.Domain.Interfaces.Repositories;
using CatalogOrders.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class CategoryRepository : ICategoryRepository
{
    private readonly AppDbContext _context;

    public CategoryRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<PagedResult<Category>> GetAllAsync(int page, int pageSize)
    {
        var query = _context.Categories.AsNoTracking();

        var totalCount = await query.CountAsync();

        var items = await query
            .OrderBy(c => c.Name)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return new PagedResult<Category>
        {
            Items = items,
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize
        };
    }

    public async Task<Category?> GetByIdAsync(Guid id) =>
        await _context.Categories.FindAsync(id);

    public async Task<bool> HasActiveProductsAsync(Guid categoryId) =>
        await _context.Products
            .AnyAsync(p => p.CategoryId == categoryId && p.IsActive);

    public async Task AddAsync(Category category) =>
        await _context.Categories.AddAsync(category);

    public void Update(Category category) =>
        _context.Categories.Update(category);

    public async Task<bool> ExistsAsync(Guid id) =>
        await _context.Categories.AnyAsync(c => c.Id == id);

    public async Task SaveChangesAsync() =>
        await _context.SaveChangesAsync();
}