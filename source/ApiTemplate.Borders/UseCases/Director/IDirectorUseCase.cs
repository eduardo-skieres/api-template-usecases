using ApiTemplate.Borders.Models;
using ApiTemplate.Borders.UseCases.Entitities;

namespace ApiTemplate.Borders.UseCases.Director;

public interface ICreateDirectorUseCase : ICreateEntityUseCase<DirectorModel>;
public interface IReadDirectorUseCase : IReadEntityUseCase<DirectorModel>;
public interface IReadAllDirectorUseCase : IReadAllEntityUseCase<DirectorModel>;
public interface IUpdateDirectorUseCase : IUpdateEntityUseCase<DirectorModel>;
public interface IDeleteDirectorUseCase : IDeleteEntityUseCase;
