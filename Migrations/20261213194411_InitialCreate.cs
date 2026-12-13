using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ArtGallery.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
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
                name: "Painters",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    Country = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: true),
                    BirthYear = table.Column<int>(type: "int", nullable: true),
                    DeathYear = table.Column<int>(type: "int", nullable: true),
                    Movement = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: true),
                    Biography = table.Column<string>(type: "nvarchar(1500)", maxLength: 1500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Painters", x => x.Id);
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
                    LoginProvider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ProviderKey = table.Column<string>(type: "nvarchar(450)", nullable: false),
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
                    LoginProvider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(450)", nullable: false),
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
                name: "Paintings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    PainterId = table.Column<int>(type: "int", nullable: false),
                    Year = table.Column<int>(type: "int", nullable: false),
                    Technique = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    Price = table.Column<decimal>(type: "decimal(14,2)", nullable: false),
                    Size = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    Description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    IsReserved = table.Column<bool>(type: "bit", nullable: false),
                    IsSold = table.Column<bool>(type: "bit", nullable: false),
                    RowVersion = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Paintings", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Paintings_Painters_PainterId",
                        column: x => x.PainterId,
                        principalTable: "Painters",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PurchaseRequests",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PaintingId = table.Column<int>(type: "int", nullable: false),
                    UserId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: false),
                    UserEmail = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    Phone = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Comment = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    ProcessedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ProcessedBy = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PurchaseRequests", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PurchaseRequests_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PurchaseRequests_Paintings_PaintingId",
                        column: x => x.PaintingId,
                        principalTable: "Paintings",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Painters",
                columns: new[] { "Id", "Biography", "BirthYear", "Country", "DeathYear", "Movement", "Name" },
                values: new object[,]
                {
                    { 1, "Маляр-мариніст, автор понад 6000 полотен. Більшу частину життя працював у Феодосії.", 1817, "Російська імперія (Крим)", 1900, "Романтизм, мариністика", "Іван Айвазовський" },
                    { 2, "Пейзажист із Маріуполя, майстер передачі світла й нічного освітлення.", 1842, "Російська імперія (Маріуполь)", 1910, "Реалізм, пейзаж", "Архип Куїнджі" },
                    { 3, "Представниця «наївного» мистецтва з Болотні на Київщині, авторка фантастичних звірів.", 1908, "Україна", 1997, "Народне мистецтво", "Марія Приймаченко" },
                    { 4, "Живописиця, професорка Київського художнього інституту, авторка картини «Хліб».", 1917, "Україна", 2005, "Реалізм, імпресіонізм", "Тетяна Яблонська" },
                    { 5, "Один із засновників Української академії мистецтв, майстер жанрового портрета.", 1875, "Україна", 1919, "Імпресіонізм", "Олександр Мурашко" },
                    { 6, "Сучасний художник, автор власної техніки «пльонтанізм»; входить до рейтингу «100 геніїв сучасності».", 1936, "Україна", null, "Пльонтанізм", "Іван Марчук" },
                    { 7, "Молода київська художниця, працює з акрилом і змішаними техніками (учасниця виставок галереї).", 1988, "Україна", null, "Сучасний живопис", "Олена Кузьменко" },
                    { 8, "Львівський художник-абстракціоніст, працює переважно з олією та темперою.", 1979, "Україна", null, "Абстракціонізм", "Андрій Бондар" }
                });

            migrationBuilder.InsertData(
                table: "Paintings",
                columns: new[] { "Id", "Description", "IsReserved", "IsSold", "PainterId", "Price", "Size", "Technique", "Title", "Year" },
                values: new object[,]
                {
                    { 1, "Бурхливе море на світанку, класичний сюжет мариніста.", false, false, 1, 2400000m, "96×130", "Олія на полотні", "Буря на морі", 1868 },
                    { 2, "Нічний пейзаж з місячною доріжкою.", false, false, 1, 1950000m, "70×95", "Олія на полотні", "Місячна ніч у Феодосії", 1880 },
                    { 3, "Хати в променях призахідного сонця.", false, false, 2, 2100000m, "81×163", "Олія на полотні", "Вечір в Україні", 1878 },
                    { 4, "Сонячна галявина з березами.", false, false, 2, 1700000m, "97×181", "Олія на полотні", "Березовий гай", 1901 },
                    { 5, "Фантастичний звір у святковому вбранні.", false, false, 3, 450000m, "62×86", "Гуаш", "Звір у червоних чоботях", 1983 },
                    { 6, "Декоративна композиція з квітами.", false, false, 3, 520000m, "62×86", "Гуаш", "Квіти виросли коло Чорнобиля", 1989 },
                    { 7, "Етюд весняного саду, написаний з натури.", false, false, 4, 680000m, "60×80", "Олія на полотні", "Весна", 1949 },
                    { 8, "Пам'яті загиблих у війні.", false, false, 4, 390000m, "100×120", "Олія на полотні", "Безіменні висоти", 1969 },
                    { 9, "Святковий ярмарок, імпресіоністична манера.", false, false, 5, 1250000m, "100×150", "Олія на полотні", "Карусель", 1906 },
                    { 10, "Історичний сюжет про запорозьких козаків.", false, false, 5, 980000m, "120×200", "Олія на полотні", "Похорон кошового", 1900 },
                    { 11, "Пейзаж, виконаний у техніці пльонтанізму.", false, false, 6, 310000m, "80×100", "Олія на полотні", "Повернення в дитинство", 2005 },
                    { 12, "Ранній період, «Голос моєї душі».", false, false, 6, 270000m, "60×70", "Темпера", "Цвіт землі", 1979 },
                    { 13, "Міський пейзаж Подолу ввечері.", false, false, 7, 38000m, "50×70", "Акрил", "Київ після дощу", 2023 },
                    { 14, "Літній етюд, акварель на бавовняному папері.", false, false, 7, 24500m, "30×40", "Акварель", "Соняхи", 2024 },
                    { 15, "Абстрактний пейзаж з колажем.", false, false, 7, 41000m, "60×60", "Змішана техніка", "Тиша", 2025 },
                    { 16, "Геометрична абстракція в теплих тонах.", false, false, 8, 56000m, "90×90", "Олія на полотні", "Ритм № 7", 2021 },
                    { 17, "Абстракція з переходами синього.", false, false, 8, 47000m, "70×100", "Темпера", "Синій простір", 2022 },
                    { 18, "Олівець і туш, підготовчий ескіз.", false, false, 8, 9800m, "21×30", "Графіка", "Ескіз до «Ритму»", 2020 }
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
                name: "IX_Painters_Name",
                table: "Painters",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Paintings_PainterId_Title",
                table: "Paintings",
                columns: new[] { "PainterId", "Title" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Paintings_Year",
                table: "Paintings",
                column: "Year");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseRequests_PaintingId",
                table: "PurchaseRequests",
                column: "PaintingId");

            migrationBuilder.CreateIndex(
                name: "IX_PurchaseRequests_UserId_PaintingId",
                table: "PurchaseRequests",
                columns: new[] { "UserId", "PaintingId" },
                unique: true);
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
                name: "PurchaseRequests");

            migrationBuilder.DropTable(
                name: "AspNetRoles");

            migrationBuilder.DropTable(
                name: "AspNetUsers");

            migrationBuilder.DropTable(
                name: "Paintings");

            migrationBuilder.DropTable(
                name: "Painters");
        }
    }
}
