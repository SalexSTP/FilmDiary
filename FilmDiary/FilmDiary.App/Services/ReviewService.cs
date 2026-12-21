using FilmDiary.Data;
using FilmDiary.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace FilmDiary.App.Services;

internal class ReviewService
{
    internal const int MinRating = 1;
    internal const int MaxRating = 10;
    internal const int MaxTextLength = 1000;

    private readonly AccountService accounts;

    public ReviewService(AccountService accounts)
    {
        this.accounts = accounts;
    }

    public void AddReview(int movieId, int rating, string text)
    {
        int userId = RequireUserId();
        text = ValidateReview(rating, text);

        using (FilmDiaryDbContext context = new FilmDiaryDbContext())
        {
            bool movieExists = context.Movies.Any(movie => movie.Id == movieId);
            if (!movieExists)
            {
                throw new ArgumentException("Няма филм с този номер.");
            }

            MovieReview review = new MovieReview
            {
                UserId = userId,
                MovieId = movieId,
                Rating = rating,
                Text = text
            };
            context.MovieReviews.Add(review);
            context.SaveChanges();
        }
    }

    public List<MovieReview> GetMyReviews()
    {
        int userId = RequireUserId();
        using (FilmDiaryDbContext context = new FilmDiaryDbContext())
        {
            return context.MovieReviews
                .Where(review => review.UserId == userId)
                .Include(review => review.Movie)
                .OrderBy(review => review.Id)
                .ToList();
        }
    }

    public MovieReview GetReview(int reviewId)
    {
        using (FilmDiaryDbContext context = new FilmDiaryDbContext())
        {
            return FindOwnedReview(context.MovieReviews.Include(review => review.Movie), reviewId);
        }
    }

    public void EditReview(int reviewId, int rating, string text)
    {
        using (FilmDiaryDbContext context = new FilmDiaryDbContext())
        {
            MovieReview review = FindOwnedReview(context.MovieReviews, reviewId);
            review.Text = ValidateReview(rating, text);
            review.Rating = rating;
            context.SaveChanges();
        }
    }

    public void DeleteReview(int reviewId)
    {
        using (FilmDiaryDbContext context = new FilmDiaryDbContext())
        {
            MovieReview review = FindOwnedReview(context.MovieReviews, reviewId);
            context.MovieReviews.Remove(review);
            context.SaveChanges();
        }
    }

    private int RequireUserId()
    {
        int? userId = accounts.CurrentUserId;
        if (!userId.HasValue)
        {
            throw new InvalidOperationException("Влезте в профила си, за да работите с рецензии.");
        }

        return userId.Value;
    }

    private MovieReview FindOwnedReview(IQueryable<MovieReview> reviewQuery, int reviewId)
    {
        int userId = RequireUserId();
        MovieReview? selectedReview = reviewQuery.SingleOrDefault(review => review.Id == reviewId && review.UserId == userId);
        if (selectedReview == null)
        {
            throw new InvalidOperationException("Нямате рецензия с този номер.");
        }

        return selectedReview;
    }

    private static string ValidateReview(int rating, string text)
    {
        if (rating < MinRating || rating > MaxRating)
        {
            throw new ArgumentException($"Оценката трябва да е от {MinRating} до {MaxRating}.");
        }

        text = text.Trim();
        if (text.Length == 0 || text.Length > MaxTextLength)
        {
            throw new ArgumentException($"Текстът трябва да е от 1 до {MaxTextLength} знака.");
        }

        return text;
    }
}
