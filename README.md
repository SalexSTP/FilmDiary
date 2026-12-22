# Филмов дневник

Конзолно приложение с C# и Entity Framework Core за разглеждане на филми и водене на личен дневник с рецензии. Проектът е на Александър С. Стоянов.

## Основни функции

- Като гост можеш да разглеждаш каталог с 12 филма в 3 жанра, да търсиш по заглавие, да филтрираш по жанр и да създадеш профил.
- След вход можеш да добавяш рецензии с оценка от 1 до 10 и текст. В „Моите рецензии“ можеш да преглеждаш, редактираш и изтриваш своите записи. Изтриването изисква потвърждение.
- Опциите в менюто се избират със стрелките и Enter. „Изход от профила“ връща приложението в режим „Гост“, а „Край на програмата“ го затваря.

## Създаване на базата и стартиране

1. Инсталирай .NET 10 SDK и стартирай SQL Server.
2. Отвори [appsettings.json](FilmDiary/FilmDiary.App/appsettings.json) и провери дали `ConnectionStrings.DefaultConnection` сочи към твоя SQL Server и желаната база. SQL потребителят трябва да има права да прилага миграции и да създаде базата, ако тя още не съществува.
3. От корена на хранилището влез в папката с `FilmDiary.slnx` и стартирай приложението.

   ```powershell
   cd FilmDiary
   dotnet run --project FilmDiary.App
   ```

При стартиране приложението прилага наличните миграции чрез `Database.Migrate()`. При първото стартиране миграцията `InitialCreate` създава таблиците и зарежда началния каталог. Базата може да се подготви и ръчно с една от командите за прилагане по-долу.

## Команди за миграции

Миграциите се пазят в `FilmDiary.Data/Migrations`. `FilmDiary.App` е стартиращият проект и съдържа настройката за връзка. Създавай нова миграция, когато променяш модела. За първото стартиране използвай наличната миграция.

### Терминал с dotnet ef

Изпълнявай командите от папката с `FilmDiary.slnx`. Ако `dotnet ef` липсва, инсталирай инструмента.

```powershell
dotnet tool install --global dotnet-ef --version 10.0.16
```

Създаване на миграция след промяна на модела.

```powershell
dotnet ef migrations add NewMigration --project FilmDiary.Data --startup-project FilmDiary.App --context FilmDiaryDbContext --output-dir Migrations
```

Прилагане на наличните миграции.

```powershell
dotnet ef database update --project FilmDiary.Data --startup-project FilmDiary.App --context FilmDiaryDbContext
```

### Package Manager Console във Visual Studio

Отвори `FilmDiary.slnx` във Visual Studio, възстанови NuGet пакетите и отвори **Tools → NuGet Package Manager → Package Manager Console**. Пакетът `Microsoft.EntityFrameworkCore.Tools` е включен във `FilmDiary.App`.

Създаване на миграция след промяна на модела.

```powershell
Add-Migration NewMigration -Project FilmDiary.Data -StartupProject FilmDiary.App -Context FilmDiaryDbContext -OutputDir Migrations
```

Прилагане на наличните миграции.

```powershell
Update-Database -Project FilmDiary.Data -StartupProject FilmDiary.App -Context FilmDiaryDbContext
```

## Текущ потребител

Приложението стартира в режим „Гост“. При успешен вход `AccountService` записва идентификатора и името на потребителя в `CurrentUserId` и `CurrentUsername`. Менюто използва тези стойности, за да покаже профила и достъпните опции. При „Изход от профила“ и двете стойности се изчистват. Те се пазят в паметта, затова след затваряне на приложението е нужен нов вход. Профилите и рецензиите остават в базата.

`ReviewService` използва `CurrentUserId`, за да свърже новата рецензия автоматично с текущия потребител. При преглед, редактиране или изтриване проверява и номера на рецензията, и нейния собственик. Паролите се съхраняват като хешове, а при вход се проверяват чрез `PasswordHasher<User>`.
