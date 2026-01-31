using ApiTemplate.Borders.Entities;
using ApiTemplate.Borders.Repositories;

namespace ApiTemplate.Repositories;

public class ActorRepository(CinemaArchiveContext context) : Repository<Actor>(context), IActorRepository;
