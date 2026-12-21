using FilmDiary.Data;
using FilmDiary.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace FilmDiary.App.Services;

internal class CatalogService
{
    public List<Movie> GetMovies(string? title = null, int? genreId = null)
    {
        using (FilmDiaryDbContext context = new FilmDiaryDbContext())
        {
            IQueryable<Movie> movies = context.Movies.Include(movie => movie.MovieGenre);

            if (title != null)
            {
                string searchTitle = title.Trim();
                if (searchTitle.Length == 0)
                {
                    throw new ArgumentException("Въведете заглавие или част от него.");
                }

                searchTitle = searchTitle.ToUpper();
                movies = movies.Where(movie => movie.Title.ToUpper().Contains(searchTitle));
            }

            if (genreId.HasValue)
            {
                movies = movies.Where(movie => movie.MovieGenreId == genreId.Value);
            }

            return movies.OrderBy(movie => movie.Id).ToList();
        }
    }

    public List<MovieGenre> GetGenres()
    {
        using (FilmDiaryDbContext context = new FilmDiaryDbContext())
        {
            return context.MovieGenres.OrderBy(genre => genre.Name).ToList();
        }
    }
}
