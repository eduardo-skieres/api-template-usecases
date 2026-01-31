using ApiTemplate.Borders.Models;
using ApiTemplate.Borders.UseCases.Entitities;

namespace ApiTemplate.Borders.UseCases.Genre;

public interface ICreateGenreUseCase : ICreateEntityUseCase<GenreModel>;
public interface IReadGenreUseCase : IReadEntityUseCase<GenreModel>;
public interface IReadAllGenreUseCase : IReadAllEntityUseCase<GenreModel>;
public interface IUpdateGenreUseCase : IUpdateEntityUseCase<GenreModel>;
public interface IDeleteGenreUseCase : IDeleteEntityUseCase;
