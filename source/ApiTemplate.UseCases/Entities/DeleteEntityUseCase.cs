using ApiTemplate.Borders.Entities;
using ApiTemplate.Borders.Exceptions;
using ApiTemplate.Borders.Models;
using ApiTemplate.Borders.Repositories;
using ApiTemplate.Borders.Shared;
using ApiTemplate.Borders.UseCases.Entitities;
using ApiTemplate.Borders.Validators;
using Microsoft.Extensions.Logging;

namespace ApiTemplate.UseCases.Services;

public abstract class DeleteEntityUseCase<TModel, TEntity>(
    IRepository<TEntity>                                   repository,
    ITraceableLogger<DeleteEntityUseCase<TModel, TEntity>> logger
) : IDeleteEntityUseCase
where TModel : IEntityModel<TModel, TEntity>
where TEntity : Entity
{
    public async Task<Result> Execute(int id)
    {
        using var scope = logger.BeginScope(nameof(Execute));

        scope.LogTrace("Querying for entity {name} with id {id}", typeof(TEntity).Name, id);

        var entity = await repository.FindAsync(id);

        if (entity != null)
        {
            repository.Delete(entity);

            await repository.SaveChangesAsync();

            scope.LogTrace("Entity {name} with id {id} was deleted", typeof(TEntity).Name, id);

            return true;
        }

        scope.LogTrace("Entity {name} with id {id} was not found", typeof(TEntity).Name, id);

        return new EntityNotFoundException();
    }
}
