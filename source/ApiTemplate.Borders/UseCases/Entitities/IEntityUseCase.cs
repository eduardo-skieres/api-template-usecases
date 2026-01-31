using ApiTemplate.Borders.Models;
using ApiTemplate.Borders.Shared;

namespace ApiTemplate.Borders.UseCases.Entitities;

public interface ICreateEntityUseCase<TModel> : IUseCase<TModel, int> where TModel : IEntityModel;
public interface IReadEntityUseCase<TModel> : IUseCase<int, TModel?> where TModel : IEntityModel;
public interface IReadAllEntityUseCase<TModel> : IUseCase<TModel[]> where TModel : IEntityModel;
public interface IUpdateEntityUseCase<TModel> : IVoidUseCase<TModel> where TModel : IEntityModel;
public interface IDeleteEntityUseCase : IVoidUseCase<int>;
