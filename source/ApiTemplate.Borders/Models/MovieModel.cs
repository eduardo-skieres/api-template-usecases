using ApiTemplate.Borders.Entities;

namespace ApiTemplate.Borders.Models;

public record MovieModel : IEntityModel<MovieModel, Movie>
{
    public required int      Id          { get; set; }
    public required string   Title       { get; set; }
    public required DateTime ReleaseYear { get; set; }

    public static MovieModel FromEntity(Movie entity) =>
        new()
        {
            Id          = entity.Id,
            ReleaseYear = entity.ReleaseYear,
            Title       = entity.Title,
        };

    public static Movie ToEntity(MovieModel model) =>
        new()
        {
            Id          = model.Id,
            ReleaseYear = model.ReleaseYear,
            Title       = model.Title,
        };
}
