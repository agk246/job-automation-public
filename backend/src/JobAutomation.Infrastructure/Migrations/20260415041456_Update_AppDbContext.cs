using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace JobAutomation.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class Update_AppDbContext : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "RoleProfiles",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    RoleKey = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    DisplayName = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                    PrioritySkillsCsv = table.Column<string>(type: "TEXT", maxLength: 2000, nullable: false),
                    BoostWordsCsv = table.Column<string>(type: "TEXT", maxLength: 1000, nullable: false),
                    IsActive = table.Column<bool>(type: "INTEGER", nullable: false),
                    DisplayOrder = table.Column<int>(type: "INTEGER", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RoleProfiles", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "RoleProfiles",
                columns: new[] { "Id", "BoostWordsCsv", "CreatedAt", "DisplayName", "DisplayOrder", "IsActive", "PrioritySkillsCsv", "RoleKey", "UpdatedAt" },
                values: new object[,]
                {
                    { new Guid("11111111-0001-0001-0001-000000000001"), "scalable, high-performance, distributed, clean architecture", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Backend .NET Engineer", 1, true, ".NET Core, C#, REST API, Microservices, SQL, Entity Framework, Performance Optimization", "Backend.NET", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("11111111-0002-0002-0002-000000000002"), "responsive UI, component-based, SPA, UX", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Full Stack .NET + Angular", 2, true, ".NET Core, Angular, TypeScript, RxJS, REST API, HTML, CSS", "FullStack.NET.Angular", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("11111111-0003-0003-0003-000000000003"), "cloud-native, resilient, scalable, secure", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Cloud / Azure Engineer", 3, true, "Azure, App Service, Azure Functions, Key Vault, Service Bus, CI/CD, Docker", "Cloud.Azure", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) }
                });

            migrationBuilder.CreateIndex(
                name: "IX_RoleProfiles_RoleKey",
                table: "RoleProfiles",
                column: "RoleKey",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "RoleProfiles");
        }
    }
}
