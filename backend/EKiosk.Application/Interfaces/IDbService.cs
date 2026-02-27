using EKiosk.Domain.Entities;
using System.Linq.Expressions;

namespace EKiosk.Application.Interfaces;

public interface IDbService
{
    Task<T?> GetAsync<T>(Expression<Func<T, bool>> predicate) where T : class;
    Task<List<T>> ListAsync<T>(Expression<Func<T, bool>>? predicate = null) where T : class;
    Task AddAsync<T>(T entity) where T : class;
    Task UpdateAsync<T>(T entity) where T : class;
    Task DeleteAsync<T>(T entity) where T : class;
    Task<int> SaveChangesAsync();
}
