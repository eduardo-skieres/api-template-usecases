using ApiTemplate.Borders.Entities;
using ApiTemplate.Borders.Models;
using ApiTemplate.Borders.Repositories;
using ApiTemplate.Borders.Shared;
using ApiTemplate.Borders.UseCases.Entitities;
using Microsoft.Extensions.Logging;

namespace ApiTemplate.UseCases.Services;

public abstract class ReadAllEntityUseCase<TModel, TEntity>(
    IRepository<TEntity>                                    repository,
    ITraceableLogger<ReadAllEntityUseCase<TModel, TEntity>> logger
) : IReadAllEntityUseCase<TModel>
where TModel : IEntityModel<TModel, TEntity>
where TEntity : Entity
{
    public async Task<Result<TModel[]>> Execute()
    {
        using var scope = logger.BeginScope(nameof(Execute));

        scope.LogTrace("Querying for all {name} entities", typeof(TEntity).Name);

        var data = (await repository.ListAsync()) .Select(TModel.FromEntity).ToArray();

        scope.LogTrace("Querying for all {name} entities", typeof(TEntity).Name);

        return data;
    }
}
