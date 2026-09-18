using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;

namespace NewtonsBiograf.API.Data.Repositories;

public class CinemaRepository<T> : ICinemaRepository<T> where T : class
{
    private readonly CinemaDbContext _context;
    private readonly DbSet<T> _dbSet;

    public CinemaRepository(CinemaDbContext context)
    {
        _context = context;
        _dbSet = _context.Set<T>();
    }

    public async Task<IEnumerable<T>> GetAllAsync() => await _dbSet.ToListAsync();
    // Applies each provided Include expression before executing the query,
    // allowing callers to eagerly load related entities (e.g. Movie, Auditorium).
    public async Task<IEnumerable<T>> GetAllAsync(params Expression<Func<T, object>>[] includes)
    {
        IQueryable<T> query = _dbSet;
        foreach (var include in includes)
        {
            query = query.Include(include);
        }
        return await query.ToListAsync();
    }
    public async Task<T?> GetByIdAsync(int id) => await _dbSet.FindAsync(id);
    public async Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate) =>
        await _dbSet.Where(predicate).ToListAsync();
    public async Task AddAsync (T entity) => await _dbSet.AddAsync(entity);
    public void Update(T entity) => _dbSet.Update(entity);
    public void Delete(T entity) => _dbSet.Remove(entity);
    public async Task<bool> SaveChangesAsync() => await _context.SaveChangesAsync() > 0;
}