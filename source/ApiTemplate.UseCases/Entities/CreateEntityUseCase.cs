using ApiTemplate.Borders.Entities;
using ApiTemplate.Borders.Models;
using ApiTemplate.Borders.Repositories;
using ApiTemplate.Borders.Shared;
using ApiTemplate.Borders.UseCases.Entitities;
using ApiTemplate.Borders.Validators;
using FluentValidation;
using Microsoft.Extensions.Logging;

namespace ApiTemplate.UseCases.Services;

public abstract class CreateEntityUseCase<TModel, TEntity>(
    IRepository<TEntity>                                   repository,
    EntityModelValidator<TModel>                           validator,
    ITraceableLogger<CreateEntityUseCase<TModel, TEntity>> logger
) : ICreateEntityUseCase<TModel>
where TModel : IEntityModel<TModel, TEntity>
where TEntity : Entity
{
    public async Task<Result<int>> Execute(TModel request)
    {
        using var scope = logger.BeginScope(nameof(Execute));

        scope.LogTrace("Validating entity {name}", typeof(TEntity).Name);

        var validation = validator.ValidateForCreate(request);

        if (validation.IsValid)
        {
            scope.LogTrace("Entity {name} is valid", typeof(TEntity).Name);

            var entity = TModel.ToEntity(request);

            repository.Create(entity);

            await repository.SaveChangesAsync();

            scope.LogTrace("Entity {name} was created", typeof(TEntity).Name);

            return entity.Id;
        }

        scope.LogTrace("Entity {name} is invalid", typeof(TEntity).Name);

        return new ValidationException(validation.Errors);
    }
}
