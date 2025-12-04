using Microsoft.EntityFrameworkCore;
using InventoryAnalytics.Persistence.Data;

namespace InventoryAnalytics.Persistence.Repositories;

public class GenericRepository
{
    private readonly InventoryDwhContext _context;

    public GenericRepository(InventoryDwhContext context)
    {
        _context = context;
    }

    public async Task AddAsync<T>(T entity) where T : class
    {
        _context.Set<T>().Add(entity);
        await _context.SaveChangesAsync();
    }

    public async Task AddRangeAsync<T>(IEnumerable<T> entities) where T : class
    {
        _context.Set<T>().AddRange(entities);
        await _context.SaveChangesAsync();
    }

    public IQueryable<T> Query<T>() where T : class
        => _context.Set<T>().AsQueryable();
}