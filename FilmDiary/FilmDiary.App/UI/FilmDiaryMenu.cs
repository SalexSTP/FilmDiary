using FilmDiary.App.Services;
using FilmDiary.Data.Models;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace FilmDiary.App.UI;

internal class FilmDiaryMenu
{
    private readonly AccountService accounts;
    private readonly CatalogService catalog;
    private readonly ReviewService reviews;

    public FilmDiaryMenu(AccountService accounts, CatalogService catalog, ReviewService reviews)
    {
        this.accounts = accounts;
        this.catalog = catalog;
        this.reviews = reviews;
    }

    public void Run()
    {
        while (true)
        {
            ConsoleInput.ClearScreen();
            Console.WriteLine("ФИЛМОВ ДНЕВНИК");
            bool signedIn = accounts.CurrentUserId.HasValue;
            if (signedIn)
            {
                Console.WriteLine($"Профил · {accounts.CurrentUsername}");
            }
            else
            {
                Console.WriteLine("Гост");
            }

            List<string> options = new List<string>
            {
                "Каталог на филмите",
                "Търсене по заглавие",
                "Филтриране по жанр"
            };

            if (signedIn)
            {
                options.Add("Нова рецензия");
                options.Add("Моите рецензии");
                options.Add("Изход от профила");
            }
            else
            {
                options.Add("Регистрация");
                options.Add("Вход в профил");
            }

            options.Add("Край на програмата");

            bool waitForEnter = true;
            try
            {
                int? choice = ConsoleInput.Select("Главно меню", options);
                if (!choice.HasValue || choice.Value == options.Count - 1)
                {
                    return;
                }

                ConsoleInput.ClearScreen();
                switch (choice.Value)
                {
                    case 0:
                        Console.WriteLine("Каталог на филмите");
                        Console.WriteLine();
                        ShowMovies(catalog.GetMovies());
                        break;
                    case 1:
                        SearchMovies();
                        break;
                    case 2:
                        waitForEnter = FilterMovies();
                        break;
                    case 3:
                        if (signedIn)
                        {
                            waitForEnter = AddReview();
                        }
                        else
                        {
                            Register();
                        }
                        break;
                    case 4:
                        if (signedIn)
                        {
                            waitForEnter = ShowMyReviews();
                        }
                        else
                        {
                            Login();
                        }
                        break;
                    case 5:
                        Logout();
                        break;
                }
            }
            catch (ArgumentException exception)
            {
                Console.WriteLine(exception.Message);
            }
            catch (InvalidOperationException exception)
            {
                Console.WriteLine(exception.Message);
            }
            catch (DbUpdateConcurrencyException)
            {
                Console.WriteLine("Записът е променен или изтрит. Отворете списъка отново.");
            }
            catch (SqlException)
            {
                Console.WriteLine("Операцията с базата данни не успя. Опитайте отново.");
            }
            catch (DbUpdateException)
            {
                Console.WriteLine("Операцията с базата данни не успя. Опитайте отново.");
            }
            catch (EndOfStreamException)
            {
                return;
            }

            if (waitForEnter && ConsoleInput.IsInteractive)
            {
                Console.WriteLine();
                Console.WriteLine("Натиснете Enter за главното меню.");
                if (Console.ReadLine() == null)
                {
                    return;
                }
            }
        }
    }

    private void Register()
    {
        string username = ConsoleInput.ReadText("Потребителско име:");
        string password = ConsoleInput.ReadPassword("Парола:");
        string confirmation = ConsoleInput.ReadPassword("Потвърдете паролата:");
        accounts.Register(username, password, confirmation);
        Console.WriteLine("Регистрацията е успешна. Изберете „Вход в профил“.");
    }

    private void Login()
    {
        string username = ConsoleInput.ReadText("Потребителско име:");
        string password = ConsoleInput.ReadPassword("Парола:");
        accounts.Login(username, password);
        Console.WriteLine("Влязохте в профила си.");
    }

    private void Logout()
    {
        accounts.Logout();
        Console.WriteLine("Излязохте от профила.");
    }

    private void SearchMovies()
    {
        string title = ConsoleInput.ReadText("Заглавие или част от него:");
        ConsoleInput.ClearScreen();
        Console.WriteLine("Резултати от търсенето");
        Console.WriteLine();
        ShowMovies(catalog.GetMovies(title: title));
    }

    private bool FilterMovies()
    {
        List<MovieGenre> genres = catalog.GetGenres();
        if (genres.Count == 0)
        {
            Console.WriteLine("Няма жанрове в каталога.");
            return true;
        }

        List<string> options = new List<string>();
        foreach (MovieGenre genre in genres)
        {
            options.Add(genre.Name);
        }

        options.Add("Назад");
        int? choice = ConsoleInput.Select("Жанрове", options);
        if (!choice.HasValue || choice.Value == genres.Count)
        {
            return false;
        }

        MovieGenre selectedGenre = genres[choice.Value];
        ConsoleInput.ClearScreen();
        Console.WriteLine($"Жанр · {selectedGenre.Name}");
        Console.WriteLine();
        ShowMovies(catalog.GetMovies(genreId: selectedGenre.Id));
        return true;
    }

    private static void ShowMovies(IReadOnlyList<Movie> movies)
    {
        if (movies.Count == 0)
        {
            Console.WriteLine("Няма намерени филми.");
            return;
        }

        foreach (Movie movie in movies)
        {
            Console.WriteLine($"{movie.Id}. {movie.Title} · {movie.MovieGenre.Name}");
            Console.WriteLine($"   {movie.Description}");
        }
    }

    private bool AddReview()
    {
        List<Movie> movies = catalog.GetMovies();
        if (movies.Count == 0)
        {
            Console.WriteLine("Няма намерени филми.");
            return true;
        }

        Console.WriteLine("Избор на филм за рецензия");
        Console.WriteLine();
        foreach (Movie movie in movies)
        {
            Console.WriteLine($"{movie.Id}. {movie.Title}");
        }

        int movieId = ConsoleInput.ReadNumber("Номер на филм (0 за назад):", 0, int.MaxValue);
        if (movieId == 0)
        {
            return false;
        }

        Movie? selectedMovie = movies.Find(movie => movie.Id == movieId);
        if (selectedMovie == null)
        {
            Console.WriteLine("Няма филм с този номер.");
            return true;
        }

        ConsoleInput.ClearScreen();
        Console.WriteLine(selectedMovie.Title);
        int rating = ReadRating();
        string text = ReadReviewText();
        reviews.AddReview(movieId, rating, text);
        Console.WriteLine("Рецензията е добавена.");
        return true;
    }

    private bool ShowMyReviews()
    {
        Console.WriteLine("Моите рецензии");
        Console.WriteLine();
        List<MovieReview> myReviews = reviews.GetMyReviews();
        if (myReviews.Count == 0)
        {
            Console.WriteLine("Все още нямате рецензии.");
        }

        foreach (MovieReview review in myReviews)
        {
            Console.WriteLine($"{review.Id}. {review.Movie.Title} · {review.Rating}/{ReviewService.MaxRating}");
        }

        int reviewId = ConsoleInput.ReadNumber("Номер на рецензия (0 за назад):", 0, int.MaxValue);
        if (reviewId == 0)
        {
            return false;
        }

        MovieReview selectedReview = reviews.GetReview(reviewId);
        ConsoleInput.ClearScreen();
        Console.WriteLine($"{selectedReview.Movie.Title} · {selectedReview.Rating}/{ReviewService.MaxRating}");
        Console.WriteLine(selectedReview.Text);

        string[] options = new string[] { "Редактиране", "Изтриване", "Назад" };
        int? choice = ConsoleInput.Select("Рецензия", options);
        if (choice == 0)
        {
            ConsoleInput.ClearScreen();
            Console.WriteLine($"Редактиране · {selectedReview.Movie.Title}");
            Console.WriteLine($"Текуща оценка: {selectedReview.Rating}/{ReviewService.MaxRating}");
            Console.WriteLine(selectedReview.Text);
            Console.WriteLine();
            int rating = ReadRating();
            string text = ReadReviewText();
            reviews.EditReview(reviewId, rating, text);
            Console.WriteLine("Рецензията е редактирана.");
            return true;
        }

        if (choice == 1)
        {
            ConsoleInput.ClearScreen();
            Console.WriteLine($"{selectedReview.Movie.Title} · {selectedReview.Rating}/{ReviewService.MaxRating}");
            string[] confirmationOptions = new string[] { "Отказ", "Да, изтрий" };
            int? confirmation = ConsoleInput.Select("Да се изтрие ли рецензията?", confirmationOptions);
            if (confirmation == 1)
            {
                reviews.DeleteReview(reviewId);
                ConsoleInput.ClearScreen();
                Console.WriteLine("Рецензията е изтрита.");
                return true;
            }
        }

        return false;
    }

    private static int ReadRating()
    {
        return ConsoleInput.ReadNumber(
            $"Оценка ({ReviewService.MinRating}–{ReviewService.MaxRating}):",
            ReviewService.MinRating, ReviewService.MaxRating);
    }

    private static string ReadReviewText()
    {
        return ConsoleInput.ReadText($"Текст на рецензията (до {ReviewService.MaxTextLength} знака):");
    }
}
