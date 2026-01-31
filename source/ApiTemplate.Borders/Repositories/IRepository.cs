using System.Linq.Expressions;
using ApiTemplate.Borders.Entities;

namespace ApiTemplate.Borders.Repositories;

public interface IRepository<T> where T : Entity
{
    public void Create(IEnumerable<T> entities);
    public void Create(T entity);
    public void Delete(IEnumerable<T> entities);
    public void Delete(T entity);
    public Task<T?> FindAsync(int id);
    public Task<T[]> ListAsync();
    public Task<T[]> ListAsync(Expression<Func<T, bool>> predicate);
    public Task SaveChangesAsync();
    public void Update(IEnumerable<T> entities);
    public void Update(T entity);
}
