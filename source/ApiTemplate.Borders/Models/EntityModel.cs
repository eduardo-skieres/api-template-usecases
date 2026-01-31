using ApiTemplate.Borders.Entities;

namespace ApiTemplate.Borders.Models;

public interface IEntityModel
{
    public int Id { get; set; }
}

public interface IEntityModel<Self, TEntity> : IEntityModel
where Self    : IEntityModel<Self, TEntity>
where TEntity : Entity
{
    public abstract static Self FromEntity(TEntity entity);
    public abstract static TEntity ToEntity(Self model);
}
