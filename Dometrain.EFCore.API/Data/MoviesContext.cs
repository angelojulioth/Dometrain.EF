using Dometrain.EFCore.API.Data.EntityMapping;
using Dometrain.EFCore.API.Models;
using Microsoft.EntityFrameworkCore;

namespace Dometrain.EFCore.API.Data;

public class MoviesContext : DbContext
{
    public DbSet<Movie> Movies => Set<Movie>();
    public DbSet<Genre> Genres => Set<Genre>();
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlServer("Data Source=localhost;Initial Catalog=MoviesDB;User Id=sa;Password=MySaPassword123;TrustServerCertificate=True;");
        optionsBuilder.LogTo(Console.WriteLine);
        base.OnConfiguring(optionsBuilder);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // modelBuilder.Entity<Movie>()
        //     .ToTable("Pictures")
        //     .HasKey(movie => movie.Id);
        // modelBuilder.Entity<Movie>()
        //     .Property(movie => movie.Title)
        //     .HasColumnType("varchar")
        //     .HasMaxLength(128)
        //     .IsRequired();
        // modelBuilder.Entity<Movie>()
        //     .Property(movie => movie.ReleaseDate)
        //     .HasColumnType("date")
        //     .IsRequired();
        // modelBuilder.Entity<Movie>()
        //     .Property(movie => movie.Synopsis)
        //     .HasColumnType("nvarchar(max)")
        //     .HasColumnName("Plot")
        //     .IsRequired(false);

        modelBuilder.ApplyConfiguration(new MovieMapping());
        modelBuilder.ApplyConfiguration(new GenreMapping());
        base.OnModelCreating(modelBuilder);
    }
}