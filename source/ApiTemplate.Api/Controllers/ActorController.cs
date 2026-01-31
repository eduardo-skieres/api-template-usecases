using ApiTemplate.Borders.Models;
using ApiTemplate.Borders.UseCases.Actor;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ApiTemplate.Api.Controllers;

[Authorize]
[ApiController]
[Route("actors")]
public sealed class ActorController(
    ICreateActorUseCase  createActorUseCase,
    IReadActorUseCase    readActorUseCase,
    IReadAllActorUseCase readAllActorUseCase,
    IUpdateActorUseCase  updateActorUseCase,
    IDeleteActorUseCase  deleteActorUseCase
) : EntityController<ActorModel>(
    createActorUseCase,
    readActorUseCase,
    readAllActorUseCase,
    updateActorUseCase,
    deleteActorUseCase
);
