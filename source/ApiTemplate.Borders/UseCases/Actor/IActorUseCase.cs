using ApiTemplate.Borders.Models;
using ApiTemplate.Borders.UseCases.Entitities;

namespace ApiTemplate.Borders.UseCases.Actor;

public interface ICreateActorUseCase : ICreateEntityUseCase<ActorModel>;
public interface IReadActorUseCase : IReadEntityUseCase<ActorModel>;
public interface IReadAllActorUseCase : IReadAllEntityUseCase<ActorModel>;
public interface IUpdateActorUseCase : IUpdateEntityUseCase<ActorModel>;
public interface IDeleteActorUseCase : IDeleteEntityUseCase;
