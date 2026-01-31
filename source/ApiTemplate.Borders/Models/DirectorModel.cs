using ApiTemplate.Borders.Entities;

namespace ApiTemplate.Borders.Models;

public record DirectorModel : IEntityModel<DirectorModel, Director>
{
    public required int      Id        { get; set; }
    public required string   Name      { get; set; }
    public required DateOnly BirthYear { get; set; }

    public static DirectorModel FromEntity(Director entity) =>
        new()
        {
            Id        = entity.Id,
            Name      = entity.Name,
            BirthYear = entity.BirthYear,
        };

    public static Director ToEntity(DirectorModel model) =>
        new()
        {
            Id        = model.Id,
            Name      = model.Name,
            BirthYear = model.BirthYear,
        };
}
