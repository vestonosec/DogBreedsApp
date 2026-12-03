using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace DogBreedsApp.Migrations
{
    /// <inheritdoc />
    public partial class InitialCleanSchema : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AspNetRoles",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUsers",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    UserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedUserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedEmail = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    EmailConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SecurityStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumberConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    TwoFactorEnabled = table.Column<bool>(type: "bit", nullable: false),
                    LockoutEnd = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    LockoutEnabled = table.Column<bool>(type: "bit", nullable: false),
                    AccessFailedCount = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUsers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "BreedGroups",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BreedGroups", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "CareRequirements",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    GroomingNeeds = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DailyExercise = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TrainingEase = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SpecialDietNotes = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CareRequirements", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetRoleClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RoleId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoleClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetRoleClaims_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetUserClaims_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserLogins",
                columns: table => new
                {
                    LoginProvider = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    ProviderKey = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    ProviderDisplayName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserLogins", x => new { x.LoginProvider, x.ProviderKey });
                    table.ForeignKey(
                        name: "FK_AspNetUserLogins_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserRoles",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    RoleId = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserRoles", x => new { x.UserId, x.RoleId });
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserTokens",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    LoginProvider = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    Value = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserTokens", x => new { x.UserId, x.LoginProvider, x.Name });
                    table.ForeignKey(
                        name: "FK_AspNetUserTokens_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "DogBreeds",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ShortDescription = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Origin = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AverageLifespanYears = table.Column<int>(type: "int", nullable: false),
                    EnergyLevel = table.Column<int>(type: "int", nullable: false),
                    ImageUrl = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    BreedGroupId = table.Column<int>(type: "int", nullable: false),
                    CareRequirementId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DogBreeds", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DogBreeds_BreedGroups_BreedGroupId",
                        column: x => x.BreedGroupId,
                        principalTable: "BreedGroups",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_DogBreeds_CareRequirements_CareRequirementId",
                        column: x => x.CareRequirementId,
                        principalTable: "CareRequirements",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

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
                table: "BreedGroups",
                columns: new[] { "Id", "Description", "Name" },
                values: new object[,]
                {
                    { 1, "Active and alert dogs known for retrieving game and field work.", "Sporting & Retrievers" },
                    { 2, "Intelligent working dogs trained to gather livestock, guard, or perform search and rescue.", "Herding & Working" },
                    { 3, "Small breed dogs primarily kept for companionship and affection.", "Companion / Toy" }
                });

            migrationBuilder.InsertData(
                table: "CareRequirements",
                columns: new[] { "Id", "DailyExercise", "GroomingNeeds", "SpecialDietNotes", "TrainingEase" },
                values: new object[,]
                {
                    { 1, "60+ minutes active exercise", "Weekly brushing, regular bath", "Monitor weight to prevent obesity", "High - very eager to please" },
                    { 2, "90+ minutes intense activity and mental training", "Brush 2-3 times per week, heavy shedding season", "High-protein diet for active dogs", "High - intelligent and disciplined" },
                    { 3, "30 minutes light walks, avoid heat", "Daily cleaning of facial wrinkles, low brushing", "Sensitive stomach, prevent overfeeding", "Moderate - can be stubborn" }
                });

            migrationBuilder.InsertData(
                table: "HealthTips",
                columns: new[] { "Id", "Category", "Content", "DogBreedId", "PublishedOn", "Title" },
                values: new object[] { 3, "Профилактика", "Годишният ветеринарен преглед помага за ранно откриване на здравословни проблеми. Не пропускайте редовното обезпаразитяване срещу вътрешни и външни паразити, както и задължителните годишни ваксини, които предпазват кучето от сериозни вирусни заболявания.", null, new DateTime(2026, 11, 22, 9, 15, 0, 0, DateTimeKind.Utc), "Профилактични прегледи и годишни ваксинации" });

            migrationBuilder.InsertData(
                table: "DogBreeds",
                columns: new[] { "Id", "AverageLifespanYears", "BreedGroupId", "CareRequirementId", "EnergyLevel", "ImageUrl", "Name", "Origin", "ShortDescription" },
                values: new object[,]
                {
                    { 1, 12, 1, 1, 4, "https://images.unsplash.com/photo-1552053831-71594a27632d", "Labrador Retriever", "Canada", "Friendly, outgoing, and high-energy companion dog." },
                    { 2, 11, 2, 2, 5, "https://images.unsplash.com/photo-1589941013453-ec89f33b5e95", "German Shepherd", "Germany", "Confident, courageous, and highly intelligent working breed." },
                    { 3, 11, 3, 3, 2, "https://images.unsplash.com/photo-1583511655857-d19b40a7a54e", "French Bulldog", "France", "Playful, adaptable, and affectionate small companion dog." },
                    { 4, 14, 3, 3, 3, "https://images.unsplash.com/photo-1612195583950-b8fd34c87093", "Dachshund (Дакел)", "Germany", "Clever, lively, and courageous small hound breed." },
                    { 5, 12, 1, 1, 4, "https://images.unsplash.com/photo-1633722715463-d30f4f325e24", "Golden Retriever", "Scotland", "Intelligent, friendly, and devoted sporting family dog." },
                    { 6, 13, 1, 1, 4, "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcTINOF_y70BP7qDc3GwGxXsij_DehMSSIfMDsUyKIfiqw&s=10", "Beagle (Бигъл)", "United Kingdom", "Curious, friendly, and merry hunting hound with great sense of smell." },
                    { 7, 13, 2, 2, 5, "https://images.unsplash.com/photo-1605568427561-40dd23c2acea", "Siberian Husky (Сибирско хъски)", "Russia", "Beautiful, energetic, and resilient sled dog with striking eyes." },
                    { 8, 14, 3, 3, 3, "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcTf6U7Ujasw6-bU2o7QFd_9OHAHxKiaXQA4dP5FbkbHLA&s=10", "Poodle (Пудел)", "France / Germany", "Exceptionally smart, active, and hypoallergenic companion dog." },
                    { 9, 13, 3, 3, 2, "https://images.unsplash.com/photo-1517849845537-4d257902454a", "Pug (Мопс)", "China", "Charming, playful, and affectionate toy breed with expressive eyes." },
                    { 10, 12, 1, 2, 4, "https://www.zoomalia.com/blogz/3431/tout-savoir-sur-levrier-afghan.jpeg", "Afghan Hound (Афганска хрътка)", "Afghanistan", "Elegantly beautiful, regal, and dignified sighthound with a long coat." },
                    { 11, 15, 3, 3, 3, "https://images.unsplash.com/photo-1560807707-8cc77767d783", "Chihuahua (Чихуахуа)", "Mexico", "Tiny companion with a big personality, fiercely loyal and lively." },
                    { 12, 12, 2, 1, 4, "https://images.unsplash.com/photo-1601758228041-f3b2795255f1", "Bull Terrier (Бултериер)", "United Kingdom", "Playful, muscular, and devoted breed with an iconic egg-shaped head." },
                    { 13, 11, 2, 2, 5, "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcSKry-6yfxN038QLTs5pI_34kpldhXi_Q7tUGcOEDegBQ&s=10", "Doberman Pinscher (Доберман)", "Germany", "Sleek, powerful, highly intelligent, and fearless guardian dog." },
                    { 14, 10, 2, 2, 4, "https://images.unsplash.com/photo-1567752881298-894bb81f9379", "Rottweiler (Ротвайлер)", "Germany", "Confident, strong, and deeply loyal protector for active families." },
                    { 15, 14, 3, 3, 3, "https://cdn5.amwws.com/a/pomerani.alle.bg/assets/dd196b20691b-c999999999/ahxedo2wblj2fha43u3mjiu.jpg", "Pomeranian (Померан)", "Germany / Poland", "Fluffy, lively, and inquisitive small dog full of personality." },
                    { 16, 13, 3, 3, 4, "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcQ2DOMTB19nYEmMWzBVvUi3H4tibGxE6PnHMT97D_wAAQ&s=10", "Miniature Pinscher (Пинчер)", "Germany", "Fearless, energetic, and compact toy breed known as the King of Toys." },
                    { 17, 13, 1, 1, 4, "https://images.unsplash.com/photo-1535930891776-0c2dfb7fda1a", "English Cocker Spaniel (Кокер шпаньол)", "United Kingdom", "Gentle, affectionate, and cheerful sporting dog with silky ears." }
                });

            migrationBuilder.InsertData(
                table: "HealthTips",
                columns: new[] { "Id", "Category", "Content", "DogBreedId", "PublishedOn", "Title" },
                values: new object[,]
                {
                    { 1, "Хранене", "Балансираната диета е основата на дългия и здравословен живот на всяко куче. Активните работни и ловни породи се нуждаят от по-високо съдържание на протеини, докато по-малките домашни кучета са склонни към наднормено тегло и изискват прецизно дозиране на порциите. Винаги осигурявайте достъп до прясна вода.", 1, new DateTime(2026, 11, 15, 10, 0, 0, 0, DateTimeKind.Utc), "Правилно хранене според възрастта и активността" },
                    { 2, "Груминг", "Редовното разресване премахва мъртвите косми, подобрява кръвообращението и предотвратява заплитането. При дългокосмести породи като Афганска хрътка и Померан разресването е необходимо поне 3-4 пъти седмично, особено по време на пролетното и есенното линеене.", 10, new DateTime(2026, 11, 18, 14, 30, 0, 0, DateTimeKind.Utc), "Грижа за козината и кожата през сезоните" },
                    { 4, "Обучение и спорт", "Високоенергийните породи като Немска овчарка, Хъски и Доберман имат нужда не само от дълги разходки, но и от команди, игри за търсене и обучение. Липсата на активност често води до скука и нежелано поведение у дома.", 2, new DateTime(2026, 11, 25, 16, 45, 0, 0, DateTimeKind.Utc), "Умствена стимулация и физически упражнения" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_AspNetRoleClaims_RoleId",
                table: "AspNetRoleClaims",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "RoleNameIndex",
                table: "AspNetRoles",
                column: "NormalizedName",
                unique: true,
                filter: "[NormalizedName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserClaims_UserId",
                table: "AspNetUserClaims",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserLogins_UserId",
                table: "AspNetUserLogins",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserRoles_RoleId",
                table: "AspNetUserRoles",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "EmailIndex",
                table: "AspNetUsers",
                column: "NormalizedEmail");

            migrationBuilder.CreateIndex(
                name: "UserNameIndex",
                table: "AspNetUsers",
                column: "NormalizedUserName",
                unique: true,
                filter: "[NormalizedUserName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_DogBreeds_BreedGroupId",
                table: "DogBreeds",
                column: "BreedGroupId");

            migrationBuilder.CreateIndex(
                name: "IX_DogBreeds_CareRequirementId",
                table: "DogBreeds",
                column: "CareRequirementId");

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
                name: "AspNetRoleClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserLogins");

            migrationBuilder.DropTable(
                name: "AspNetUserRoles");

            migrationBuilder.DropTable(
                name: "AspNetUserTokens");

            migrationBuilder.DropTable(
                name: "FavoriteBreeds");

            migrationBuilder.DropTable(
                name: "HealthTips");

            migrationBuilder.DropTable(
                name: "Reviews");

            migrationBuilder.DropTable(
                name: "AspNetRoles");

            migrationBuilder.DropTable(
                name: "AspNetUsers");

            migrationBuilder.DropTable(
                name: "DogBreeds");

            migrationBuilder.DropTable(
                name: "BreedGroups");

            migrationBuilder.DropTable(
                name: "CareRequirements");
        }
    }
}
