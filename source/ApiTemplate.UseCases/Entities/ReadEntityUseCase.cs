using ApiTemplate.Borders.Entities;
using ApiTemplate.Borders.Exceptions;
using ApiTemplate.Borders.Models;
using ApiTemplate.Borders.Repositories;
using ApiTemplate.Borders.Shared;
using ApiTemplate.Borders.UseCases.Entitities;
using Microsoft.Extensions.Logging;

namespace ApiTemplate.UseCases.Services;

public abstract class ReadEntityUseCase<TModel, TEntity>(
    IRepository<TEntity>                                 repository,
    ITraceableLogger<ReadEntityUseCase<TModel, TEntity>> logger
) : IReadEntityUseCase<TModel>
where TModel : IEntityModel<TModel, TEntity>
where TEntity : Entity
{
    public async Task<Result<TModel?>> Execute(int id)
    {
        using var scope = logger.BeginScope(nameof(Execute));

        scope.LogTrace("Querying for entity {name} with id {id}", typeof(TEntity).Name, id);

        if (await repository.FindAsync(id) is TEntity entity)
        {
            scope.LogTrace("Entity {name} with id {id} was found", typeof(TEntity).Name, id);

            return TModel.FromEntity(entity);
        }
        else
        {
            scope.LogTrace("Entity {name} was not found", typeof(TEntity).Name);

            return new EntityNotFoundException();
        }
    }
}
