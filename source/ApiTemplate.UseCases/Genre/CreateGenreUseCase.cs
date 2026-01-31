using ApiTemplate.Borders.Models;
using ApiTemplate.Borders.Repositories;
using ApiTemplate.Borders.Shared;
using ApiTemplate.Borders.UseCases.Genre;
using ApiTemplate.Borders.Validators;
using ApiTemplate.UseCases.Services;

namespace ApiTemplate.UseCases.Genre;

public class CreateGenreUseCase(IGenreRepository repository, GenreValidator validator, ITraceableLogger<CreateGenreUseCase> tracer)
    : CreateEntityUseCase<GenreModel, Borders.Entities.Genre>(repository, validator, tracer), ICreateGenreUseCase;

public class ReadGenreUseCase(IGenreRepository repository, ITraceableLogger<ReadGenreUseCase> tracer)
    : ReadEntityUseCase<GenreModel, Borders.Entities.Genre>(repository, tracer), IReadGenreUseCase;

public class ReadAllGenreUseCase(IGenreRepository repository, ITraceableLogger<ReadAllGenreUseCase> tracer)
    : ReadAllEntityUseCase<GenreModel, Borders.Entities.Genre>(repository, tracer), IReadAllGenreUseCase;

public class UpdateGenreUseCase(IGenreRepository repository, GenreValidator validator, ITraceableLogger<UpdateGenreUseCase> tracer)
    : UpdateEntityUseCase<GenreModel, Borders.Entities.Genre>(repository, validator, tracer), IUpdateGenreUseCase;

public class DeleteGenreUseCase(IGenreRepository repository, ITraceableLogger<DeleteGenreUseCase> tracer)
    : DeleteEntityUseCase<GenreModel, Borders.Entities.Genre>(repository, tracer), IDeleteGenreUseCase;
