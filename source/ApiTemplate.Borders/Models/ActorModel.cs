using ApiTemplate.Borders.Entities;

namespace ApiTemplate.Borders.Models;

public record ActorModel : IEntityModel<ActorModel, Actor>
{
    public required int      Id        { get; set; }
    public required string   Name      { get; set; }
    public required DateOnly BirthYear { get; set; }

    public static ActorModel FromEntity(Actor entity) =>
        new()
        {
            Id        = entity.Id,
            Name      = entity.Name,
            BirthYear = entity.BirthYear,
        };

    public static Actor ToEntity(ActorModel model) =>
        new()
        {
            Id        = model.Id,
            Name      = model.Name,
            BirthYear = model.BirthYear,
        };
}
