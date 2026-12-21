using FilmDiary.Data.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FilmDiary.Data.Configurations;

internal class MovieGenreConfiguration : IEntityTypeConfiguration<MovieGenre>
{
    public void Configure(EntityTypeBuilder<MovieGenre> builder)
    {
        builder.HasIndex(genre => genre.Name)
            .IsUnique();

        builder.HasData(
            new MovieGenre
            {
                Id = 1,
                Name = "Научна фантастика"
            },
            new MovieGenre
            {
                Id = 2,
                Name = "Драма"
            },
            new MovieGenre
            {
                Id = 3,
                Name = "Анимация"
            });
    }
}
