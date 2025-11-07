using Dometrain.EFCore.API.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Dometrain.EFCore.API.Data.EntityMapping;

public class GenreMapping : IEntityTypeConfiguration<Genre>
{
    public void Configure(EntityTypeBuilder<Genre> builder)
    {
        builder.ToTable("Genres")
            .HasKey(genre => genre.Id);
        builder.Property(genre => genre.Name)
            .HasColumnType("varchar")
            .HasMaxLength(128)
            .IsRequired();
    }
}