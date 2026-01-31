using ApiTemplate.Borders.Models;
using ApiTemplate.Borders.UseCases.Director;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ApiTemplate.Api.Controllers;

[Authorize]
[ApiController]
[Route("directors")]
public sealed class DirectorController(
    ICreateDirectorUseCase  createDirectorUseCase,
    IReadDirectorUseCase    readDirectorUseCase,
    IReadAllDirectorUseCase readAllDirectorUseCase,
    IUpdateDirectorUseCase  updateDirectorUseCase,
    IDeleteDirectorUseCase  deleteDirectorUseCase
) : EntityController<DirectorModel>(
    createDirectorUseCase,
    readDirectorUseCase,
    readAllDirectorUseCase,
    updateDirectorUseCase,
    deleteDirectorUseCase
);
