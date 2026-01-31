namespace ApiTemplate.Borders.Entities;

public record Movie : Entity
{
    public string   Title       { get; init; } = "";
    public DateTime ReleaseYear { get; init; }

    public ICollection<Actor>    Actors    { get; init; } = [];
    public ICollection<Director> Directors { get; init; } = [];
    public ICollection<Genre>    Genres    { get; init; } = [];

    public Movie() { }
    public Movie(int id) : base(id) { }
}
