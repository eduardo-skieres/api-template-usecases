namespace ApiTemplate.Borders.Entities;

public record Actor : Entity
{
    public string   Name      { get; init; } = "";
    public DateOnly BirthYear { get; init; }

    public ICollection<Movie> Movies { get; init; } = [];

    public Actor() { }
    public Actor(int id) : base(id) { }
}
