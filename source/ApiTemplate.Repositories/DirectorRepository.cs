using ApiTemplate.Borders.Entities;
using ApiTemplate.Borders.Repositories;

namespace ApiTemplate.Repositories;

public class DirectorRepository(CinemaArchiveContext context) : Repository<Director>(context), IDirectorRepository;
