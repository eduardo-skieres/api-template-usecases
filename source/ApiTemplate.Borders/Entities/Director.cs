namespace ApiTemplate.Borders.Entities;

public record Director : Entity
{
    public string   Name      { get; init; } = "";
    public DateOnly BirthYear { get; init; }

    public ICollection<Movie> Movies { get; init; } = [];

    public Director() { }
    public Director(int id) : base(id) { }
}
