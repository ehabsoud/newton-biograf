using System.Linq.Expressions;

namespace NewtonsBiograf.API.Data.Repositories;

public interface ICinemaRepository<T> where T : class
{
    Task<IEnumerable<T>> GetAllAsync();
    Task<T?> GetByIdAsync(int id);

    // Filters against the database (the expression is translated to SQL by EF Core),
    // rather than loading everything and filtering in memory.
    Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate);

    Task AddAsync(T entity);
    void Update(T entity);
    void Delete(T entity);
    Task<bool> SaveChangesAsync();
}