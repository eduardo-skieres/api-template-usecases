using ApiTemplate.Borders.Entities;
using ApiTemplate.Borders.Models;
using ApiTemplate.Borders.Repositories;
using ApiTemplate.Borders.Shared;
using ApiTemplate.Borders.UseCases.Entitities;
using ApiTemplate.Borders.Validators;
using FluentValidation;
using Microsoft.Extensions.Logging;

namespace ApiTemplate.UseCases.Services;

public abstract class UpdateEntityUseCase<TModel, TEntity>(
    IRepository<TEntity>                                   repository,
    EntityModelValidator<TModel>                           validator,
    ITraceableLogger<UpdateEntityUseCase<TModel, TEntity>> logger
) : IUpdateEntityUseCase<TModel>
where TModel : IEntityModel<TModel, TEntity>
where TEntity : Entity
{
    public async Task<Result> Execute(TModel request)
    {
        using var scope = logger.BeginScope(nameof(Execute));

        scope.LogTrace("Validating entity {name}", typeof(TEntity).Name);

        var validation = validator.ValidateForUpdate(request);

        if (validation.IsValid)
        {
            scope.LogTrace("Entity {name} is valid", typeof(TEntity).Name);

            repository.Update(TModel.ToEntity(request));

            await repository.SaveChangesAsync();

            scope.LogTrace("Entity {name} was updated", typeof(TEntity).Name);

            return true;
        }

        scope.LogTrace("Entity {name} is invalid", typeof(TEntity).Name);

        return new ValidationException(validation.Errors);
    }
}
