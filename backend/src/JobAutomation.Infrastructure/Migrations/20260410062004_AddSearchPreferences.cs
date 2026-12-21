using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace JobAutomation.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddSearchPreferences : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "SearchBlacklist",
                table: "UserSettings",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SearchDatePosted",
                table: "UserSettings",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SearchExperienceLevel",
                table: "UserSettings",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SearchKeywords",
                table: "UserSettings",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SearchLocation",
                table: "UserSettings",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "SearchMaxResults",
                table: "UserSettings",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<bool>(
                name: "SearchRemoteOnly",
                table: "UserSettings",
                type: "INTEGER",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "SearchBlacklist",
                table: "UserSettings");

            migrationBuilder.DropColumn(
                name: "SearchDatePosted",
                table: "UserSettings");

            migrationBuilder.DropColumn(
                name: "SearchExperienceLevel",
                table: "UserSettings");

            migrationBuilder.DropColumn(
                name: "SearchKeywords",
                table: "UserSettings");

            migrationBuilder.DropColumn(
                name: "SearchLocation",
                table: "UserSettings");

            migrationBuilder.DropColumn(
                name: "SearchMaxResults",
                table: "UserSettings");

            migrationBuilder.DropColumn(
                name: "SearchRemoteOnly",
                table: "UserSettings");
        }
    }
}
