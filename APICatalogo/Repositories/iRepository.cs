using System.Linq.Expressions;

namespace APICatalogo.Repositories;

public interface IRepository<T> where T : class
{
    // Cuidado para não violar o princípio ISP

    Task<IEnumerable<T>> GetAllAsync();

    Task<T?> GetAsync(Expression<Func<T, bool>> predicate);

    T Create(T entity);

    T Update(T entity);

    T Delete(T entity);
}