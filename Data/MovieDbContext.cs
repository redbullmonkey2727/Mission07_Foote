using Microsoft.EntityFrameworkCore;
using Mission07_Foote.Models;

namespace Mission07_Foote.Data;

/// <summary>
/// EF Core context for Joel's movie collection.
/// The underlying SQLite database is pre-populated and ships with the project.
/// </summary>
public class MovieDbContext : DbContext
{
    public MovieDbContext(DbContextOptions<MovieDbContext> options) : base(options)
    {
    }

    public DbSet<Movie> Movies { get; set; } = null!;
    public DbSet<Category> Categories { get; set; } = null!;
}
