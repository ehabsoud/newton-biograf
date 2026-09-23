using System.Linq.Expressions;

namespace NewtonsBiograf.API.Data.Repositories;

public interface ICinemaRepository<T> where T : class
{
    Task<IEnumerable<T>> GetAllAsync();
    
    // Overload that eagerly loads related entities (e.g. Movie, Auditorium for a Showtime),
    // so callers don't need to bypass the repository with a direct DbContext query.
    Task<IEnumerable<T>> GetAllAsync(params Expression<Func<T, object>>[] includes);
    
    Task<T?> GetByIdAsync(int id);

    // Filters against the database (the expression is translated to SQL by EF Core),
    // rather than loading everything and filtering in memory.
    Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate);

    Task AddAsync(T entity);
    void Update(T entity);
    void Delete(T entity);
    Task<bool> SaveChangesAsync();
}