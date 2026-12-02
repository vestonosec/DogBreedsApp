using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace DogBreedsApp.Migrations
{
    /// <inheritdoc />
    public partial class AddReviewsFavoritesAndHealthTips : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "AspNetUserTokens",
                type: "nvarchar(128)",
                maxLength: 128,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AlterColumn<string>(
                name: "LoginProvider",
                table: "AspNetUserTokens",
                type: "nvarchar(128)",
                maxLength: 128,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AlterColumn<string>(
                name: "ProviderKey",
                table: "AspNetUserLogins",
                type: "nvarchar(128)",
                maxLength: 128,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AlterColumn<string>(
                name: "LoginProvider",
                table: "AspNetUserLogins",
                type: "nvarchar(128)",
                maxLength: 128,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.CreateTable(
                name: "FavoriteBreeds",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    DogBreedId = table.Column<int>(type: "int", nullable: false),
                    AddedOn = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FavoriteBreeds", x => new { x.UserId, x.DogBreedId });
                    table.ForeignKey(
                        name: "FK_FavoriteBreeds_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_FavoriteBreeds_DogBreeds_DogBreedId",
                        column: x => x.DogBreedId,
                        principalTable: "DogBreeds",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "HealthTips",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    Content = table.Column<string>(type: "nvarchar(3000)", maxLength: 3000, nullable: false),
                    Category = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    PublishedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DogBreedId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HealthTips", x => x.Id);
                    table.ForeignKey(
                        name: "FK_HealthTips_DogBreeds_DogBreedId",
                        column: x => x.DogBreedId,
                        principalTable: "DogBreeds",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Reviews",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Comment = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    Rating = table.Column<int>(type: "int", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DogBreedId = table.Column<int>(type: "int", nullable: false),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Reviews", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Reviews_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Reviews_DogBreeds_DogBreedId",
                        column: x => x.DogBreedId,
                        principalTable: "DogBreeds",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "HealthTips",
                columns: new[] { "Id", "Category", "Content", "DogBreedId", "PublishedOn", "Title" },
                values: new object[,]
                {
                    { 1, "Хранене", "Балансираната диета е основата на дългия и здравословен живот на всяко куче. Активните работни и ловни породи се нуждаят от по-високо съдържание на протеини, докато по-малките домашни кучета са склонни към наднормено тегло и изискват прецизно дозиране на порциите. Винаги осигурявайте достъп до прясна вода.", 1, new DateTime(2026, 11, 15, 10, 0, 0, 0, DateTimeKind.Utc), "Правилно хранене според възрастта и активността" },
                    { 2, "Груминг", "Редовното разресване премахва мъртвите косми, подобрява кръвообращението и предотвратява заплитането. При дългокосмести породи като Афганска хрътка и Померан разресването е необходимо поне 3-4 пъти седмично, особено по време на пролетното и есенното линеене.", 10, new DateTime(2026, 11, 18, 14, 30, 0, 0, DateTimeKind.Utc), "Грижа за козината и кожата през сезоните" },
                    { 3, "Профилактика", "Годишният ветеринарен преглед помага за ранно откриване на здравословни проблеми. Не пропускайте редовното обезпаразитяване срещу вътрешни и външни паразити, както и задължителните годишни ваксини, които предпазват кучето от сериозни вирусни заболявания.", null, new DateTime(2026, 11, 22, 9, 15, 0, 0, DateTimeKind.Utc), "Профилактични прегледи и годишни ваксинации" },
                    { 4, "Обучение и спорт", "Високоенергийните породи като Немска овчарка, Хъски и Доберман имат нужда не само от дълги разходки, но и от команди, игри за търсене и обучение. Липсата на активност често води до скука и нежелано поведение у дома.", 2, new DateTime(2026, 11, 25, 16, 45, 0, 0, DateTimeKind.Utc), "Умствена стимулация и физически упражнения" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_FavoriteBreeds_DogBreedId",
                table: "FavoriteBreeds",
                column: "DogBreedId");

            migrationBuilder.CreateIndex(
                name: "IX_HealthTips_DogBreedId",
                table: "HealthTips",
                column: "DogBreedId");

            migrationBuilder.CreateIndex(
                name: "IX_Reviews_DogBreedId",
                table: "Reviews",
                column: "DogBreedId");

            migrationBuilder.CreateIndex(
                name: "IX_Reviews_UserId",
                table: "Reviews",
                column: "UserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "FavoriteBreeds");

            migrationBuilder.DropTable(
                name: "HealthTips");

            migrationBuilder.DropTable(
                name: "Reviews");

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "AspNetUserTokens",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(128)",
                oldMaxLength: 128);

            migrationBuilder.AlterColumn<string>(
                name: "LoginProvider",
                table: "AspNetUserTokens",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(128)",
                oldMaxLength: 128);

            migrationBuilder.AlterColumn<string>(
                name: "ProviderKey",
                table: "AspNetUserLogins",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(128)",
                oldMaxLength: 128);

            migrationBuilder.AlterColumn<string>(
                name: "LoginProvider",
                table: "AspNetUserLogins",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(128)",
                oldMaxLength: 128);
        }
    }
}
