namespace CatalogOrders.Infrastructure.Repositories;

using CatalogOrders.Domain.Entities;
using CatalogOrders.Domain.Interfaces.Repositories;
using CatalogOrders.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
public class UserRepository : IUserRepository
{
    private readonly AppDbContext _context;

    public UserRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<User?> GetByEmailAsync(string email) =>
        await _context.Users
            .FirstOrDefaultAsync(u => u.Email == email && u.IsActive);

    public async Task AddAsync(User user) =>
        await _context.Users.AddAsync(user);
}