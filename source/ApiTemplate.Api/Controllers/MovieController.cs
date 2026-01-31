using ApiTemplate.Borders.Models;
using ApiTemplate.Borders.UseCases.Movie;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ApiTemplate.Api.Controllers;

[Authorize]
[ApiController]
[Route("movies")]
public sealed class MovieController(
    ICreateMovieUseCase  createMovieUseCase,
    IReadMovieUseCase    readMovieUseCase,
    IReadAllMovieUseCase readAllMovieUseCase,
    IUpdateMovieUseCase  updateMovieUseCase,
    IDeleteMovieUseCase  deleteMovieUseCase
) : EntityController<MovieModel>(
    createMovieUseCase,
    readMovieUseCase,
    readAllMovieUseCase,
    updateMovieUseCase,
    deleteMovieUseCase
);
