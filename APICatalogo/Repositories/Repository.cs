using APICatalogo.Context;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace APICatalogo.Repositories;

public class Repository<T> : IRepository<T> where T : class
{
    protected readonly AppDbContext _context;

    public Repository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<T>> GetAllAsync()
    {
        return await _context.Set<T>()
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<T?> GetAsync(Expression<Func<T, bool>> predicate)
    {
        return await _context.Set<T>()
            .AsNoTracking()
            .FirstOrDefaultAsync(predicate);
    }

    public T Create(T entity)
    {
        if (entity is null)
            throw new ArgumentNullException(nameof(entity));

        _context.Set<T>().Add(entity);

        return entity;
    }

    public T Update(T entity)
    {
        if (entity is null)
            throw new ArgumentNullException(nameof(entity));

        _context.Entry(entity).State = EntityState.Modified;

        return entity;
    }

    public T Delete(T entity)
    {
        if (entity is null)
            throw new ArgumentNullException(nameof(entity));

        _context.Set<T>().Remove(entity);

        return entity;
    }
}