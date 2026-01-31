using ApiTemplate.Borders.Models;
using ApiTemplate.Borders.UseCases.Genre;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ApiTemplate.Api.Controllers;

[Authorize]
[ApiController]
[Route("genres")]
public sealed class GenreController(
    ICreateGenreUseCase  createGenreUseCase,
    IReadGenreUseCase    readGenreUseCase,
    IReadAllGenreUseCase readAllGenreUseCase,
    IUpdateGenreUseCase  updateGenreUseCase,
    IDeleteGenreUseCase  deleteGenreUseCase
) : EntityController<GenreModel>(
    createGenreUseCase,
    readGenreUseCase,
    readAllGenreUseCase,
    updateGenreUseCase,
    deleteGenreUseCase
);
