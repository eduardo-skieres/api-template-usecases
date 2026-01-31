namespace ApiTemplate.Borders.Entities;

public record Genre : Entity
{
    public string Name { get; init; } = "";

    public ICollection<Movie> Movies { get; init; } = [];

    public Genre() { }
    public Genre(int id) : base(id) { }
}
