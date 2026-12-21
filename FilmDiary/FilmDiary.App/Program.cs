using System.Text;
using FilmDiary.App.Services;
using FilmDiary.App.UI;
using FilmDiary.Data;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace FilmDiary.App;

internal class Program
{
    private static int Main()
    {
        Console.InputEncoding = Encoding.UTF8;
        Console.OutputEncoding = Encoding.UTF8;

        const string databaseError = "Базата данни не може да се подготви. Проверете дали SQL Server работи и дали връзката в настройките е правилна.";
        try
        {
            using (FilmDiaryDbContext context = new FilmDiaryDbContext())
            {
                context.Database.Migrate();
            }
        }
        catch (SqlException)
        {
            Console.Error.WriteLine(databaseError);
            return 1;
        }
        catch (InvalidOperationException)
        {
            Console.Error.WriteLine(databaseError);
            return 1;
        }
        
        AccountService accounts = new AccountService();
        CatalogService catalog = new CatalogService();
        ReviewService reviews = new ReviewService(accounts);
        FilmDiaryMenu menu = new FilmDiaryMenu(accounts, catalog, reviews);
        menu.Run();
        return 0;
    }
}
