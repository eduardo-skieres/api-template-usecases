using ApiTemplate.Borders.Entities;
using ApiTemplate.Borders.Repositories;

namespace ApiTemplate.Repositories;

public class GenreRepository(CinemaArchiveContext context) : Repository<Genre>(context), IGenreRepository;
