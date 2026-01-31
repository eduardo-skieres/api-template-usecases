using ApiTemplate.Borders.Models;
using ApiTemplate.Borders.Repositories;
using ApiTemplate.Borders.Shared;
using ApiTemplate.Borders.UseCases.Movie;
using ApiTemplate.Borders.Validators;
using ApiTemplate.UseCases.Services;

namespace ApiTemplate.UseCases.Movie;

public class CreateMovieUseCase(IMovieRepository repository, MovieValidator validator, ITraceableLogger<CreateMovieUseCase> tracer)
    : CreateEntityUseCase<MovieModel, Borders.Entities.Movie>(repository, validator, tracer), ICreateMovieUseCase;

public class ReadMovieUseCase(IMovieRepository repository, ITraceableLogger<ReadMovieUseCase> tracer)
    : ReadEntityUseCase<MovieModel, Borders.Entities.Movie>(repository, tracer), IReadMovieUseCase;

public class ReadAllMovieUseCase(IMovieRepository repository, ITraceableLogger<ReadAllMovieUseCase> tracer)
    : ReadAllEntityUseCase<MovieModel, Borders.Entities.Movie>(repository, tracer), IReadAllMovieUseCase;

public class UpdateMovieUseCase(IMovieRepository repository, MovieValidator validator, ITraceableLogger<UpdateMovieUseCase> tracer)
    : UpdateEntityUseCase<MovieModel, Borders.Entities.Movie>(repository, validator, tracer), IUpdateMovieUseCase;

public class DeleteMovieUseCase(IMovieRepository repository, ITraceableLogger<DeleteMovieUseCase> tracer)
    : DeleteEntityUseCase<MovieModel, Borders.Entities.Movie>(repository, tracer), IDeleteMovieUseCase;
