using FilmDiary.Data;
using FilmDiary.Data.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace FilmDiary.App.Services;

internal class AccountService
{
    private const int MaxUsernameLength = 50;
    private const int MaxPasswordLength = 128;
    private readonly PasswordHasher<User> passwordHasher = new PasswordHasher<User>();

    public int? CurrentUserId { get; private set; }
    public string? CurrentUsername { get; private set; }

    public void Register(string username, string password, string confirmation)
    {
        RequireGuest();
        username = username.Trim();

        if (username.Length == 0 || username.Length > MaxUsernameLength)
        {
            throw new ArgumentException($"Потребителското име трябва да е от 1 до {MaxUsernameLength} знака.");
        }

        if (string.IsNullOrWhiteSpace(password) || password.Length > MaxPasswordLength)
        {
            throw new ArgumentException($"Въведете парола с дължина до {MaxPasswordLength} знака, която не е само интервали.");
        }

        if (password != confirmation)
        {
            throw new ArgumentException("Паролите не съвпадат.");
        }

        using (FilmDiaryDbContext context = new FilmDiaryDbContext())
        {
            User user = new User();
            user.Username = username;
            user.PasswordHash = passwordHasher.HashPassword(user, password);
            context.Users.Add(user);

            try
            {
                context.SaveChanges();
            }
            catch (DbUpdateException exception)
            {
                SqlException? sqlException = exception.InnerException as SqlException;
                if (sqlException != null && (sqlException.Number == 2601 || sqlException.Number == 2627))
                {
                    throw new InvalidOperationException("Потребителското име вече се използва.", exception);
                }

                throw;
            }
        }
    }

    public void Login(string username, string password)
    {
        RequireGuest();
        username = username.Trim();

        if (username.Length == 0 || username.Length > MaxUsernameLength
            || string.IsNullOrWhiteSpace(password) || password.Length > MaxPasswordLength)
        {
            throw new ArgumentException("Невалидно потребителско име или парола.");
        }

        using (FilmDiaryDbContext context = new FilmDiaryDbContext())
        {
            User? user = context.Users.SingleOrDefault(account => account.Username == username);
            if (user == null)
            {
                throw new ArgumentException("Невалидно потребителско име или парола.");
            }

            PasswordVerificationResult verification = passwordHasher.VerifyHashedPassword(user, user.PasswordHash, password);
            if (verification == PasswordVerificationResult.Failed)
            {
                throw new ArgumentException("Невалидно потребителско име или парола.");
            }

            CurrentUserId = user.Id;
            CurrentUsername = user.Username;
        }
    }

    public void Logout()
    {
        CurrentUserId = null;
        CurrentUsername = null;
    }

    private void RequireGuest()
    {
        if (CurrentUserId.HasValue)
        {
            throw new InvalidOperationException("Първо излезте от текущия профил.");
        }
    }
}
