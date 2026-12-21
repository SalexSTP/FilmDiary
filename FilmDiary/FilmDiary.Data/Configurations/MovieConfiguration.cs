using FilmDiary.Data.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FilmDiary.Data.Configurations;

internal class MovieConfiguration : IEntityTypeConfiguration<Movie>
{
    public void Configure(EntityTypeBuilder<Movie> builder)
    {
        builder.HasOne(movie => movie.MovieGenre)
            .WithMany(genre => genre.Movies)
            .HasForeignKey(movie => movie.MovieGenreId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasData(
            new Movie
            {
                Id = 1,
                MovieGenreId = 1,
                Title = "Интерстелар",
                Description = "Пилот се отправя отвъд Слънчевата система в търсене на нов дом за човечеството."
            },
            new Movie
            {
                Id = 2,
                MovieGenreId = 1,
                Title = "Първи контакт",
                Description = "Езиковед се опитва да разбере посланието на извънземни посетители."
            },
            new Movie
            {
                Id = 3,
                MovieGenreId = 1,
                Title = "Марсианецът",
                Description = "Астронавт, останал сам на Марс, използва науката, за да оцелее до спасителната мисия."
            },
            new Movie
            {
                Id = 4,
                MovieGenreId = 1,
                Title = "Дюн",
                Description = "Млад наследник пристига на пустинна планета, от която зависи бъдещето на империята."
            },
            new Movie
            {
                Id = 5,
                MovieGenreId = 2,
                Title = "Изкуплението Шоушенк",
                Description = "Приятелството между двама затворници им помага да запазят надеждата си."
            },
            new Movie
            {
                Id = 6,
                MovieGenreId = 2,
                Title = "Форест Гъмп",
                Description = "Един необикновен житейски път минава през ключови събития от историята на САЩ."
            },
            new Movie
            {
                Id = 7,
                MovieGenreId = 2,
                Title = "Обществото на мъртвите поети",
                Description = "Учител по литература насърчава учениците си да мислят самостоятелно."
            },
            new Movie
            {
                Id = 8,
                MovieGenreId = 2,
                Title = "В преследване на щастието",
                Description = "Баща търси стабилна работа и се грижи за малкия си син в труден период."
            },
            new Movie
            {
                Id = 9,
                MovieGenreId = 3,
                Title = "УОЛ-И",
                Description = "Самотен робот напуска опустялата Земя след среща с роботизиран изследовател."
            },
            new Movie
            {
                Id = 10,
                MovieGenreId = 3,
                Title = "Рататуй",
                Description = "Плъх с талант за готвене намира неочакван съюзник в парижки ресторант."
            },
            new Movie
            {
                Id = 11,
                MovieGenreId = 3,
                Title = "Отвътре навън",
                Description = "Емоциите на момиче се опитват да му помогнат да свикне с нов град."
            },
            new Movie
            {
                Id = 12,
                MovieGenreId = 3,
                Title = "Как да си дресираш дракон",
                Description = "Млад викинг се сприятелява с дракон и преосмисля традициите на своето село."
            });
    }
}
