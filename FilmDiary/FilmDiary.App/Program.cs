using System.Text;
using FilmDiary.App.Services;
using FilmDiary.App.UI;
using FilmDiary.Data;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace FilmDiary.App;

internal class Program
{
    private static void Main()
    {
        Console.InputEncoding = Encoding.UTF8;
        Console.OutputEncoding = Encoding.UTF8;

        Console.WriteLine("Свързване със SQL Server...");

        try
        {
            using (FilmDiaryDbContext context = new FilmDiaryDbContext())
            {
                context.Database.Migrate();
            }
        }
        catch (SqlException)
        {
            Console.Error.WriteLine(
                "Базата данни не може да се подготви. Провери дали SQL Server е стартиран и дали връзката в appsettings.json е правилна.");
            return;
        }
        catch (InvalidOperationException exception)
        {
            Console.Error.WriteLine(exception.Message);
            return;
        }

        AccountService accounts = new AccountService();
        CatalogService catalog = new CatalogService();
        ReviewService reviews = new ReviewService(accounts);
        FilmDiaryMenu menu = new FilmDiaryMenu(accounts, catalog, reviews);
        menu.Run();
    }
}
