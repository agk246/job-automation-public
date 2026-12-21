using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace JobAutomation.Infrastructure.Migrations
{
  /// <inheritdoc />
  public partial class AddUserSettingsAndLinkedInFields : Migration
  {
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
      migrationBuilder.AddColumn<bool>(
          name: "EasyApply",
          table: "Jobs",
          type: "INTEGER",
          nullable: false,
          defaultValue: false);

      migrationBuilder.CreateTable(
          name: "UserSettings",
          columns: table => new
          {
            UserId = table.Column<string>(type: "TEXT", maxLength: 128, nullable: false),
            Name = table.Column<string>(type: "TEXT", nullable: true),
            Email = table.Column<string>(type: "TEXT", nullable: true),
            Phone = table.Column<string>(type: "TEXT", nullable: true),
            YearsOfExperience = table.Column<int>(type: "INTEGER", nullable: true),
            DesiredSalary = table.Column<decimal>(type: "TEXT", nullable: true),
            WorkAuthorization = table.Column<string>(type: "TEXT", nullable: true),
            WillingToRelocate = table.Column<bool>(type: "INTEGER", nullable: false),
            LinkedInCookie = table.Column<string>(type: "TEXT", nullable: true),
            UpdatedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
          },
          constraints: table =>
          {
            table.PrimaryKey("PK_UserSettings", x => x.UserId);
          });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
      migrationBuilder.DropTable(
          name: "UserSettings");

      migrationBuilder.DropColumn(
          name: "EasyApply",
          table: "Jobs");
    }
  }
}
