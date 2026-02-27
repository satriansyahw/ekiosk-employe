using EKiosk.Application.Interfaces;
using EKiosk.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace EKiosk.Infrastructure.Services;

public class DbService : IDbService
{
    private readonly EKioskDbContext _context;

    public DbService(EKioskDbContext context)
    {
        _context = context;
    }

    public async Task<T?> GetAsync<T>(Expression<Func<T, bool>> predicate) where T : class
    {
        return await _context.Set<T>().FirstOrDefaultAsync(predicate);
    }

    public async Task<List<T>> ListAsync<T>(Expression<Func<T, bool>>? predicate = null) where T : class
    {
        var query = _context.Set<T>().AsQueryable();
        if (predicate != null) query = query.Where(predicate);
        return await query.ToListAsync();
    }

    public async Task AddAsync<T>(T entity) where T : class
    {
        await _context.Set<T>().AddAsync(entity);
    }

    public async Task UpdateAsync<T>(T entity) where T : class
    {
         _context.Set<T>().Update(entity);
         await Task.CompletedTask;
    }

    public async Task DeleteAsync<T>(T entity) where T : class
    {
        _context.Set<T>().Remove(entity);
        await Task.CompletedTask;
    }

    public async Task<int> SaveChangesAsync()
    {
        return await _context.SaveChangesAsync();
    }
}
