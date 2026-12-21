using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace JobAutomation.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddSkillSynonyms : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "PreferredJobTitle",
                table: "UserSettings",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PrimarySkillsCsv",
                table: "UserSettings",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SecondarySkillsCsv",
                table: "UserSettings",
                type: "TEXT",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "SkillSynonyms",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    RawForm = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                    CanonicalForm = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                    Source = table.Column<string>(type: "TEXT", maxLength: 30, nullable: false, defaultValue: "seeded"),
                    SeenCount = table.Column<int>(type: "INTEGER", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SkillSynonyms", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "SkillSynonyms",
                columns: new[] { "Id", "CanonicalForm", "CreatedAt", "RawForm", "SeenCount", "Source", "UpdatedAt" },
                values: new object[,]
                {
                    { new Guid("20260418-0001-4000-a000-000000000000"), ".NET", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), ".net 10", 1, "seeded", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("20260418-0002-4000-a000-000000000000"), ".NET", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), ".net 6", 1, "seeded", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("20260418-0003-4000-a000-000000000000"), ".NET", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), ".net 7", 1, "seeded", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("20260418-0004-4000-a000-000000000000"), ".NET", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), ".net 8", 1, "seeded", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("20260418-0005-4000-a000-000000000000"), ".NET", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), ".net 9", 1, "seeded", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("20260418-0006-4000-a000-000000000000"), ".NET", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), ".net core", 1, "seeded", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("20260418-0007-4000-a000-000000000000"), "Azure DevOps", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "ado", 1, "seeded", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("20260418-0008-4000-a000-000000000000"), "AWS", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "amazon web services", 1, "seeded", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("20260418-0009-4000-a000-000000000000"), "Angular", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "angularjs", 1, "seeded", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("20260418-0010-4000-a000-000000000000"), "Kafka", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "apache kafka", 1, "seeded", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("20260418-0011-4000-a000-000000000000"), "ASP.NET Core", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "asp.net", 1, "seeded", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("20260418-0012-4000-a000-000000000000"), "ASP.NET Core", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "asp.net mvc", 1, "seeded", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("20260418-0013-4000-a000-000000000000"), "SQS", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "aws sqs", 1, "seeded", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("20260418-0014-4000-a000-000000000000"), "Azure DevOps", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "azure devops", 1, "seeded", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("20260418-0015-4000-a000-000000000000"), "BigQuery", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "big query", 1, "seeded", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("20260418-0016-4000-a000-000000000000"), "C#", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "c# .net", 1, "seeded", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("20260418-0017-4000-a000-000000000000"), "CI/CD", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "ci cd", 1, "seeded", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("20260418-0018-4000-a000-000000000000"), "CI/CD", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "ci/cd", 1, "seeded", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("20260418-0019-4000-a000-000000000000"), "Cosmos DB", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "cosmos", 1, "seeded", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("20260418-0020-4000-a000-000000000000"), "Cosmos DB", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "cosmos db", 1, "seeded", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("20260418-0021-4000-a000-000000000000"), ".NET", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "dotnet", 1, "seeded", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("20260418-0022-4000-a000-000000000000"), "DynamoDB", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "dynamo", 1, "seeded", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("20260418-0023-4000-a000-000000000000"), "DynamoDB", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "dynamo db", 1, "seeded", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("20260418-0024-4000-a000-000000000000"), "Elasticsearch", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "elastic", 1, "seeded", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("20260418-0025-4000-a000-000000000000"), "Express", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "express.js", 1, "seeded", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("20260418-0026-4000-a000-000000000000"), "Express", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "expressjs", 1, "seeded", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("20260418-0027-4000-a000-000000000000"), "FastAPI", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "fast api", 1, "seeded", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("20260418-0028-4000-a000-000000000000"), "GitHub", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "git hub", 1, "seeded", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("20260418-0029-4000-a000-000000000000"), "GitHub Actions", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "github actions", 1, "seeded", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("20260418-0030-4000-a000-000000000000"), "GCP", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "google cloud", 1, "seeded", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("20260418-0031-4000-a000-000000000000"), "GCP", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "google cloud platform", 1, "seeded", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("20260418-0032-4000-a000-000000000000"), "gRPC", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "grpc", 1, "seeded", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("20260418-0033-4000-a000-000000000000"), "Hugging Face", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "hugging face", 1, "seeded", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("20260418-0034-4000-a000-000000000000"), "J2EE", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "j2ee", 1, "seeded", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("20260418-0035-4000-a000-000000000000"), "J2EE", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "java ee", 1, "seeded", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("20260418-0036-4000-a000-000000000000"), "Jenkins", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "jenkins ci", 1, "seeded", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("20260418-0037-4000-a000-000000000000"), "JavaScript", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "js", 1, "seeded", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("20260418-0038-4000-a000-000000000000"), "Kubernetes", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "k8s", 1, "seeded", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("20260418-0039-4000-a000-000000000000"), "Kubernetes", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "kube", 1, "seeded", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("20260418-0040-4000-a000-000000000000"), "LangChain", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "lang chain", 1, "seeded", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("20260418-0041-4000-a000-000000000000"), "Azure", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "microsoft azure", 1, "seeded", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("20260418-0042-4000-a000-000000000000"), "SQL Server", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "microsoft sql server", 1, "seeded", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("20260418-0043-4000-a000-000000000000"), "MongoDB", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "mongo", 1, "seeded", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("20260418-0044-4000-a000-000000000000"), "SQL Server", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "ms sql", 1, "seeded", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("20260418-0045-4000-a000-000000000000"), "SQL Server", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "mssql", 1, "seeded", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("20260418-0046-4000-a000-000000000000"), "NestJS", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "nestjs", 1, "seeded", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("20260418-0047-4000-a000-000000000000"), "Next.js", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "nextjs", 1, "seeded", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("20260418-0048-4000-a000-000000000000"), "Node.js", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "node", 1, "seeded", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("20260418-0049-4000-a000-000000000000"), "Node.js", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "nodejs", 1, "seeded", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("20260418-0050-4000-a000-000000000000"), "NoSQL", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "nosql", 1, "seeded", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("20260418-0051-4000-a000-000000000000"), "OpenAI", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "open ai", 1, "seeded", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("20260418-0052-4000-a000-000000000000"), "PostgreSQL", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "postgres", 1, "seeded", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("20260418-0053-4000-a000-000000000000"), "Python", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "py", 1, "seeded", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("20260418-0054-4000-a000-000000000000"), "RabbitMQ", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "rabbit mq", 1, "seeded", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("20260418-0055-4000-a000-000000000000"), "React", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "react.js", 1, "seeded", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("20260418-0056-4000-a000-000000000000"), "React", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "reactjs", 1, "seeded", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("20260418-0057-4000-a000-000000000000"), "REST API", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "rest", 1, "seeded", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("20260418-0058-4000-a000-000000000000"), "REST API", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "restful", 1, "seeded", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("20260418-0059-4000-a000-000000000000"), "REST API", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "restful api", 1, "seeded", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("20260418-0060-4000-a000-000000000000"), "Semantic Kernel", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "semantic kernel", 1, "seeded", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("20260418-0061-4000-a000-000000000000"), "Azure Service Bus", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "service bus", 1, "seeded", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("20260418-0062-4000-a000-000000000000"), "Spring Boot", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "spring", 1, "seeded", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("20260418-0063-4000-a000-000000000000"), "Spring Boot", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "spring framework", 1, "seeded", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("20260418-0064-4000-a000-000000000000"), "Spring Boot", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "spring mvc", 1, "seeded", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("20260418-0065-4000-a000-000000000000"), "Terraform", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "tf", 1, "seeded", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("20260418-0066-4000-a000-000000000000"), "TypeScript", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "ts", 1, "seeded", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("20260418-0067-4000-a000-000000000000"), "Vue.js", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "vue", 1, "seeded", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("20260418-0068-4000-a000-000000000000"), "Vue.js", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "vuejs", 1, "seeded", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) }
                });

            migrationBuilder.CreateIndex(
                name: "IX_SkillSynonyms_RawForm",
                table: "SkillSynonyms",
                column: "RawForm",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SkillSynonyms");

            migrationBuilder.DropColumn(
                name: "PreferredJobTitle",
                table: "UserSettings");

            migrationBuilder.DropColumn(
                name: "PrimarySkillsCsv",
                table: "UserSettings");

            migrationBuilder.DropColumn(
                name: "SecondarySkillsCsv",
                table: "UserSettings");
        }
    }
}
