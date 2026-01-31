using ApiTemplate.Borders.Entities;
using ApiTemplate.Borders.Repositories;

namespace ApiTemplate.Repositories;

public class MovieRepository(CinemaArchiveContext context) : Repository<Movie>(context), IMovieRepository;
