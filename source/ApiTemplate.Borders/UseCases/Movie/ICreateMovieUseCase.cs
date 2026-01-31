using ApiTemplate.Borders.Models;
using ApiTemplate.Borders.UseCases.Entitities;

namespace ApiTemplate.Borders.UseCases.Movie;

public interface ICreateMovieUseCase : ICreateEntityUseCase<MovieModel>;
public interface IReadMovieUseCase : IReadEntityUseCase<MovieModel>;
public interface IReadAllMovieUseCase : IReadAllEntityUseCase<MovieModel>;
public interface IUpdateMovieUseCase : IUpdateEntityUseCase<MovieModel>;
public interface IDeleteMovieUseCase : IDeleteEntityUseCase;

