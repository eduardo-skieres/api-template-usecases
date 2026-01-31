using ApiTemplate.Borders.Models;
using ApiTemplate.Borders.Repositories;
using ApiTemplate.Borders.Shared;
using ApiTemplate.Borders.UseCases.Actor;
using ApiTemplate.Borders.Validators;
using ApiTemplate.UseCases.Services;

namespace ApiTemplate.UseCases.Actor;

public class CreateActorUseCase(IActorRepository repository, ActorValidator validator, ITraceableLogger<CreateActorUseCase> tracer)
    : CreateEntityUseCase<ActorModel, Borders.Entities.Actor>(repository, validator, tracer), ICreateActorUseCase;

public class ReadActorUseCase(IActorRepository repository, ITraceableLogger<ReadActorUseCase> tracer)
    : ReadEntityUseCase<ActorModel, Borders.Entities.Actor>(repository, tracer), IReadActorUseCase;

public class ReadAllActorUseCase(IActorRepository repository, ITraceableLogger<ReadAllActorUseCase> tracer)
    : ReadAllEntityUseCase<ActorModel, Borders.Entities.Actor>(repository, tracer), IReadAllActorUseCase;

public class UpdateActorUseCase(IActorRepository repository, ActorValidator validator, ITraceableLogger<UpdateActorUseCase> tracer)
    : UpdateEntityUseCase<ActorModel, Borders.Entities.Actor>(repository, validator, tracer), IUpdateActorUseCase;

public class DeleteActorUseCase(IActorRepository repository, ITraceableLogger<DeleteActorUseCase> tracer)
    : DeleteEntityUseCase<ActorModel, Borders.Entities.Actor>(repository, tracer), IDeleteActorUseCase;
