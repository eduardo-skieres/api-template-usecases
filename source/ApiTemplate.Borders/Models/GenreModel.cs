using ApiTemplate.Borders.Entities;

namespace ApiTemplate.Borders.Models;

public record GenreModel : IEntityModel<GenreModel, Genre>
{
    public record struct GenreRef(int Id, string Name);

    public required int    Id   { get; set; }
    public required string Name { get; set; }

    public static GenreModel FromEntity(Genre entity) =>
        new()
        {
            Id   = entity.Id,
            Name = entity.Name,
        };

    public static Genre ToEntity(GenreModel model) =>
        new()
        {
            Id   = model.Id,
            Name = model.Name,
        };
}
