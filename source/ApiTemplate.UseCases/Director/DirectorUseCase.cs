using ApiTemplate.Borders.Models;
using ApiTemplate.Borders.Repositories;
using ApiTemplate.Borders.Shared;
using ApiTemplate.Borders.UseCases.Director;
using ApiTemplate.Borders.Validators;
using ApiTemplate.UseCases.Services;

namespace ApiTemplate.UseCases.Director;

public class CreateDirectorUseCase(IDirectorRepository repository, DirectorValidator validator, ITraceableLogger<CreateDirectorUseCase> tracer)
    : CreateEntityUseCase<DirectorModel, Borders.Entities.Director>(repository, validator, tracer), ICreateDirectorUseCase;

public class ReadDirectorUseCase(IDirectorRepository repository, ITraceableLogger<ReadDirectorUseCase> tracer)
    : ReadEntityUseCase<DirectorModel, Borders.Entities.Director>(repository, tracer), IReadDirectorUseCase;

public class ReadAllDirectorUseCase(IDirectorRepository repository, ITraceableLogger<ReadAllDirectorUseCase> tracer)
    : ReadAllEntityUseCase<DirectorModel, Borders.Entities.Director>(repository, tracer), IReadAllDirectorUseCase;

public class UpdateDirectorUseCase(IDirectorRepository repository, DirectorValidator validator, ITraceableLogger<UpdateDirectorUseCase> tracer)
    : UpdateEntityUseCase<DirectorModel, Borders.Entities.Director>(repository, validator, tracer), IUpdateDirectorUseCase;

public class DeleteDirectorUseCase(IDirectorRepository repository, ITraceableLogger<DeleteDirectorUseCase> tracer)
    : DeleteEntityUseCase<DirectorModel, Borders.Entities.Director>(repository, tracer), IDeleteDirectorUseCase;
