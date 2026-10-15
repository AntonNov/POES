using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace VoltageRegulatorApp.Migrations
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
                    Id = table.Column<string>(type: "TEXT", nullable: false),
                    Name = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true),
                    NormalizedName = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUsers",
                columns: table => new
                {
                    Id = table.Column<string>(type: "TEXT", nullable: false),
                    UserName = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true),
                    NormalizedUserName = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true),
                    Email = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true),
                    NormalizedEmail = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true),
                    EmailConfirmed = table.Column<bool>(type: "INTEGER", nullable: false),
                    PasswordHash = table.Column<string>(type: "TEXT", nullable: true),
                    SecurityStamp = table.Column<string>(type: "TEXT", nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "TEXT", nullable: true),
                    PhoneNumber = table.Column<string>(type: "TEXT", nullable: true),
                    PhoneNumberConfirmed = table.Column<bool>(type: "INTEGER", nullable: false),
                    TwoFactorEnabled = table.Column<bool>(type: "INTEGER", nullable: false),
                    LockoutEnd = table.Column<DateTimeOffset>(type: "TEXT", nullable: true),
                    LockoutEnabled = table.Column<bool>(type: "INTEGER", nullable: false),
                    AccessFailedCount = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUsers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "LinearRegulators",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    RegulatorName = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    OutputVoltage = table.Column<decimal>(type: "TEXT", nullable: false),
                    MaxOutputCurrent = table.Column<decimal>(type: "TEXT", nullable: false),
                    DropoutVoltage = table.Column<decimal>(type: "TEXT", nullable: false),
                    InputVoltageMin = table.Column<decimal>(type: "TEXT", nullable: false),
                    InputVoltageMax = table.Column<decimal>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LinearRegulators", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetRoleClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    RoleId = table.Column<string>(type: "TEXT", nullable: false),
                    ClaimType = table.Column<string>(type: "TEXT", nullable: true),
                    ClaimValue = table.Column<string>(type: "TEXT", nullable: true)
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
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    UserId = table.Column<string>(type: "TEXT", nullable: false),
                    ClaimType = table.Column<string>(type: "TEXT", nullable: true),
                    ClaimValue = table.Column<string>(type: "TEXT", nullable: true)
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
                    LoginProvider = table.Column<string>(type: "TEXT", nullable: false),
                    ProviderKey = table.Column<string>(type: "TEXT", nullable: false),
                    ProviderDisplayName = table.Column<string>(type: "TEXT", nullable: true),
                    UserId = table.Column<string>(type: "TEXT", nullable: false)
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
                    UserId = table.Column<string>(type: "TEXT", nullable: false),
                    RoleId = table.Column<string>(type: "TEXT", nullable: false)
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
                    UserId = table.Column<string>(type: "TEXT", nullable: false),
                    LoginProvider = table.Column<string>(type: "TEXT", nullable: false),
                    Name = table.Column<string>(type: "TEXT", nullable: false),
                    Value = table.Column<string>(type: "TEXT", nullable: true)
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

            migrationBuilder.InsertData(
                table: "LinearRegulators",
                columns: new[] { "Id", "DropoutVoltage", "InputVoltageMax", "InputVoltageMin", "MaxOutputCurrent", "OutputVoltage", "RegulatorName" },
                values: new object[,]
                {
                    { 1, 2.0m, 36.0m, 3.0m, 1.5m, 1.25m, "LM317" },
                    { 2, 2.0m, 36.0m, 3.0m, 1.5m, 1.25m, "LM337" },
                    { 3, 2.0m, 35.0m, 7.0m, 1.0m, 5.0m, "LM7805" },
                    { 4, 2.0m, 35.0m, 11.0m, 1.0m, 9.0m, "LM7809" },
                    { 5, 2.0m, 35.0m, 14.0m, 1.0m, 12.0m, "LM7812" },
                    { 6, 1.2m, 15.0m, 4.5m, 0.8m, 3.3m, "LM1117-3.3" },
                    { 7, 1.2m, 15.0m, 6.5m, 0.8m, 5.0m, "LM1117-5.0" },
                    { 8, 1.1m, 15.0m, 4.4m, 0.8m, 3.3m, "LD1117-3.3" },
                    { 9, 1.1m, 15.0m, 6.1m, 0.8m, 5.0m, "LD1117-5.0" },
                    { 10, 1.5m, 25.0m, 4.8m, 1.5m, 3.3m, "LT1086-3.3" },
                    { 11, 1.5m, 25.0m, 6.5m, 1.5m, 5.0m, "LT1086-5.0" },
                    { 12, 1.5m, 25.0m, 13.5m, 1.5m, 12.0m, "LT1086-12" },
                    { 13, 0.5m, 26.0m, 5.5m, 1.0m, 5.0m, "LM2940-5.0" },
                    { 14, 0.5m, 26.0m, 9.5m, 1.0m, 9.0m, "LM2940-9.0" },
                    { 15, 0.5m, 26.0m, 3.8m, 0.5m, 3.3m, "LM2937-3.3" },
                    { 16, 0.5m, 26.0m, 5.5m, 0.5m, 5.0m, "LM2937-5.0" },
                    { 17, 0.4m, 30.0m, 3.7m, 0.1m, 3.3m, "LP2950-3.3" },
                    { 18, 0.4m, 30.0m, 5.4m, 0.1m, 5.0m, "LP2950-5.0" },
                    { 19, 1.7m, 30.0m, 6.7m, 0.1m, 5.0m, "L78L05" },
                    { 20, 1.7m, 30.0m, 13.7m, 0.1m, 12.0m, "L78L12" },
                    { 21, 2.0m, 35.0m, 7.0m, 0.5m, 5.0m, "L78M05" },
                    { 22, 2.0m, 35.0m, 14.0m, 0.5m, 12.0m, "L78M12" },
                    { 23, 2.0m, 35.0m, 17.0m, 0.5m, 15.0m, "L78M15" },
                    { 24, 2.0m, 35.0m, 7.0m, 1.0m, 5.0m, "KA7805" },
                    { 25, 2.0m, 35.0m, 14.0m, 1.0m, 12.0m, "KA7812" },
                    { 26, 2.0m, 35.0m, 17.0m, 1.0m, 15.0m, "KA7815" },
                    { 27, 1.3m, 20.0m, 4.6m, 1.5m, 3.3m, "LD1086-3.3" },
                    { 28, 1.3m, 20.0m, 6.3m, 1.5m, 5.0m, "LD1086-5.0" },
                    { 29, 1.3m, 20.0m, 13.3m, 1.5m, 12.0m, "LD1086-12" },
                    { 30, 2.0m, 32.0m, 4.2m, 5.0m, 1.25m, "LM338" },
                    { 31, 1.7m, 30.0m, 14.0m, 0.7m, 12.0m, "TL783-12" },
                    { 32, 1.7m, 30.0m, 17.0m, 0.7m, 15.0m, "TL783-15" },
                    { 33, 2.0m, 35.0m, 14.0m, 1.0m, 12.0m, "UA7812" },
                    { 34, 2.0m, 35.0m, 7.0m, 1.0m, 5.0m, "UA7805" },
                    { 35, 2.0m, 35.0m, 7.0m, 1.0m, 5.0m, "NCP7805" },
                    { 36, 2.0m, 35.0m, 14.0m, 1.0m, 12.0m, "NCP7812" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_AspNetRoleClaims_RoleId",
                table: "AspNetRoleClaims",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "RoleNameIndex",
                table: "AspNetRoles",
                column: "NormalizedName",
                unique: true);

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
                name: "LinearRegulators");

            migrationBuilder.DropTable(
                name: "AspNetRoles");

            migrationBuilder.DropTable(
                name: "AspNetUsers");
        }
    }
}
