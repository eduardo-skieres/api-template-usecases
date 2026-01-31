using ApiTemplate.Borders.Entities;
using Microsoft.EntityFrameworkCore;

namespace ApiTemplate.Repositories;

public class CinemaArchiveContext(DbContextOptions<CinemaArchiveContext> options) : DbContext(options)
{
    public required DbSet<Actor>    Actors    { get; init; }
    public required DbSet<Director> Directors { get; init; }
    public required DbSet<Genre>    Genres    { get; init; }
    public required DbSet<Movie>    Movies    { get; init; }

    private void DetectState()
    {
        foreach (var entry in this.ChangeTracker.Entries<Entity>())
        {
            if (entry.Entity.Id != default)
            {
                entry.State = entry.Entity.KeyOnly ? EntityState.Unchanged : EntityState.Modified;
            }
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var baseEntityType = typeof(Entity);

        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            if (!entityType.ClrType.IsAbstract && baseEntityType.IsAssignableFrom(entityType.ClrType))
            {
                modelBuilder.Entity(entityType.ClrType).Ignore(nameof(Entity.KeyOnly));
            }
        }
    }

    public override int SaveChanges()
    {
        this.DetectState();

        return base.SaveChanges();
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        this.DetectState();

        return base.SaveChangesAsync(cancellationToken);
    }

    public override Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess, CancellationToken cancellationToken = default)
    {
        this.DetectState();

        return base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
    }
}
