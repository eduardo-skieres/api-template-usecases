using ApiTemplate.Borders.Entities;
using ApiTemplate.Borders.Repositories;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace ApiTemplate.Repositories;

public abstract class Repository<T>(CinemaArchiveContext context) : IRepository<T> where T : Entity
{
    private readonly CinemaArchiveContext context = context;
    private readonly DbSet<T>             set     = context.Set<T>();

    public virtual void Create(T entity) =>
        this.set.Add(entity);

    public virtual void Create(IEnumerable<T> entities) =>
        this.set.AddRange(entities);

    public virtual void Delete(T entity) =>
        this.set.Remove(entity);

    public virtual void Delete(IEnumerable<T> entities) =>
        this.set.RemoveRange(entities);

    public virtual Task<T?> FindAsync(int id) =>
        this.set.FirstOrDefaultAsync(x => x.Id == id);

    public virtual Task<T[]> ListAsync() =>
        this.set.ToArrayAsync();

    public virtual Task<T[]> ListAsync(Expression<Func<T, bool>> predicate) =>
        this.set.Where(predicate).ToArrayAsync();

    public virtual async Task SaveChangesAsync() =>
        await this.context.SaveChangesAsync();

    public virtual void Update(T entity) =>
        this.set.Update(entity);

    public virtual void Update(IEnumerable<T> entities) =>
        this.set.UpdateRange(entities);
}
