using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace FilmDiary.Data.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "MovieGenres",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MovieGenres", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Username = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Movies",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    MovieGenreId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Movies", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Movies_MovieGenres_MovieGenreId",
                        column: x => x.MovieGenreId,
                        principalTable: "MovieGenres",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "MovieReviews",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    MovieId = table.Column<int>(type: "int", nullable: false),
                    Rating = table.Column<int>(type: "int", nullable: false),
                    Text = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MovieReviews", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MovieReviews_Movies_MovieId",
                        column: x => x.MovieId,
                        principalTable: "Movies",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_MovieReviews_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "MovieGenres",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { 1, "Научна фантастика" },
                    { 2, "Драма" },
                    { 3, "Анимация" }
                });

            migrationBuilder.InsertData(
                table: "Movies",
                columns: new[] { "Id", "Description", "MovieGenreId", "Title" },
                values: new object[,]
                {
                    { 1, "Пилот се отправя отвъд Слънчевата система в търсене на нов дом за човечеството.", 1, "Интерстелар" },
                    { 2, "Езиковед се опитва да разбере посланието на извънземни посетители.", 1, "Първи контакт" },
                    { 3, "Астронавт, останал сам на Марс, използва науката, за да оцелее до спасителната мисия.", 1, "Марсианецът" },
                    { 4, "Млад наследник пристига на пустинна планета, от която зависи бъдещето на империята.", 1, "Дюн" },
                    { 5, "Приятелството между двама затворници им помага да запазят надеждата си.", 2, "Изкуплението Шоушенк" },
                    { 6, "Един необикновен житейски път минава през ключови събития от историята на САЩ.", 2, "Форест Гъмп" },
                    { 7, "Учител по литература насърчава учениците си да мислят самостоятелно.", 2, "Обществото на мъртвите поети" },
                    { 8, "Баща търси стабилна работа и се грижи за малкия си син в труден период.", 2, "В преследване на щастието" },
                    { 9, "Самотен робот напуска опустялата Земя след среща с роботизиран изследовател.", 3, "УОЛ-И" },
                    { 10, "Плъх с талант за готвене намира неочакван съюзник в парижки ресторант.", 3, "Рататуй" },
                    { 11, "Емоциите на момиче се опитват да му помогнат да свикне с нов град.", 3, "Отвътре навън" },
                    { 12, "Млад викинг се сприятелява с дракон и преосмисля традициите на своето село.", 3, "Как да си дресираш дракон" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_MovieGenres_Name",
                table: "MovieGenres",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_MovieReviews_MovieId",
                table: "MovieReviews",
                column: "MovieId");

            migrationBuilder.CreateIndex(
                name: "IX_MovieReviews_UserId",
                table: "MovieReviews",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Movies_MovieGenreId",
                table: "Movies",
                column: "MovieGenreId");

            migrationBuilder.CreateIndex(
                name: "IX_Users_Username",
                table: "Users",
                column: "Username",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "MovieReviews");

            migrationBuilder.DropTable(
                name: "Movies");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropTable(
                name: "MovieGenres");
        }
    }
}
