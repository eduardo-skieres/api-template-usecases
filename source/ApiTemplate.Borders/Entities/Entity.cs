namespace ApiTemplate.Borders.Entities;

public record Entity
{
    public int  Id      { get; init; }

    public bool KeyOnly { get; }

    public Entity() { }

    public Entity(int id)
    {
        this.Id      = id;
        this.KeyOnly = true;
    }
}
