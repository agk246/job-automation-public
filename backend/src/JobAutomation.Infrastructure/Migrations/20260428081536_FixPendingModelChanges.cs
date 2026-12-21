using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace JobAutomation.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class FixPendingModelChanges : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Remove any auto-recorded synonym rows whose RawForm values conflict with the
            // seeded rows being updated below.  These were inserted by RecordVariantAsync
            // during previous optimisation runs with different GUIDs.
            migrationBuilder.Sql(@"
                DELETE FROM SkillSynonyms
                WHERE RawForm IN (
                    'data visualization tools','datavisualization','datavisualizationtools',
                    'etl tools','etl/elt','etltools',
                    'hibernate orm','hibernateorm','jpa/hibernate','jpahibernate',
                    'looker studio','lookerstudio',
                    'java 8','java8','java 11','java11','java 17','java17','java 21','java21',
                    'spring-boot','springboot',
                    'aspnetcore','asp-net-core',
                    'entityframework','entityframeworkcore',
                    'github actions','githubactions',
                    'azuredevops','googlecloud',
                    'msbi','power-bi','powerbi','power bi desktop',
                    'relational database','relationaldatabase','relationaldatabases',
                    'py','pyspark','pytorch','rabbit mq','rds','react.js','reactjs',
                    'redshift','relational database','rest','restful','restful api',
                    'rmq','s3','semantic kernel','service bus','signalr','sk-learn','sklearn',
                    'sns','spring','spring framework','spring mvc','sqs','tensorflow',
                    'tf','ts','vue','vuejs','wcf','wpf'
                )
                AND Id NOT LIKE '20260418-%';
            ");

            migrationBuilder.UpdateData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0016-4000-a000-000000000000"),
                column: "RawForm",
                value: "asp-net-core");

            migrationBuilder.UpdateData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0017-4000-a000-000000000000"),
                column: "RawForm",
                value: "asp.net");

            migrationBuilder.UpdateData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0018-4000-a000-000000000000"),
                columns: new[] { "CanonicalForm", "RawForm" },
                values: new object[] { "ASP.NET Core", "asp.net mvc" });

            migrationBuilder.UpdateData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0019-4000-a000-000000000000"),
                columns: new[] { "CanonicalForm", "RawForm" },
                values: new object[] { "ASP.NET Core", "aspnetcore" });

            migrationBuilder.UpdateData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0020-4000-a000-000000000000"),
                columns: new[] { "CanonicalForm", "RawForm" },
                values: new object[] { "SQS", "aws sqs" });

            migrationBuilder.UpdateData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0021-4000-a000-000000000000"),
                columns: new[] { "CanonicalForm", "RawForm" },
                values: new object[] { "Azure DevOps", "azure devops" });

            migrationBuilder.UpdateData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0022-4000-a000-000000000000"),
                columns: new[] { "CanonicalForm", "RawForm" },
                values: new object[] { "Azure DevOps", "azuredevops" });

            migrationBuilder.UpdateData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0023-4000-a000-000000000000"),
                columns: new[] { "CanonicalForm", "RawForm" },
                values: new object[] { "BigQuery", "big query" });

            migrationBuilder.UpdateData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0024-4000-a000-000000000000"),
                columns: new[] { "CanonicalForm", "RawForm" },
                values: new object[] { "Blazor", "blazor" });

            migrationBuilder.UpdateData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0025-4000-a000-000000000000"),
                columns: new[] { "CanonicalForm", "RawForm" },
                values: new object[] { "C#", "c# .net" });

            migrationBuilder.UpdateData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0026-4000-a000-000000000000"),
                columns: new[] { "CanonicalForm", "RawForm" },
                values: new object[] { "CI/CD", "ci cd" });

            migrationBuilder.UpdateData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0027-4000-a000-000000000000"),
                columns: new[] { "CanonicalForm", "RawForm" },
                values: new object[] { "CI/CD", "ci/cd" });

            migrationBuilder.UpdateData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0028-4000-a000-000000000000"),
                columns: new[] { "CanonicalForm", "RawForm" },
                values: new object[] { "Cosmos DB", "cosmos" });

            migrationBuilder.UpdateData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0029-4000-a000-000000000000"),
                columns: new[] { "CanonicalForm", "RawForm" },
                values: new object[] { "Cosmos DB", "cosmos db" });

            migrationBuilder.UpdateData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0030-4000-a000-000000000000"),
                columns: new[] { "CanonicalForm", "RawForm" },
                values: new object[] { "Data Visualization", "data visualization tools" });

            migrationBuilder.UpdateData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0031-4000-a000-000000000000"),
                columns: new[] { "CanonicalForm", "RawForm" },
                values: new object[] { "Data Visualization", "datavisualization" });

            migrationBuilder.UpdateData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0032-4000-a000-000000000000"),
                columns: new[] { "CanonicalForm", "RawForm" },
                values: new object[] { "Data Visualization", "datavisualizationtools" });

            migrationBuilder.UpdateData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0033-4000-a000-000000000000"),
                columns: new[] { "CanonicalForm", "RawForm" },
                values: new object[] { ".NET", "dotnet" });

            migrationBuilder.UpdateData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0034-4000-a000-000000000000"),
                columns: new[] { "CanonicalForm", "RawForm" },
                values: new object[] { "DynamoDB", "dynamo" });

            migrationBuilder.UpdateData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0035-4000-a000-000000000000"),
                columns: new[] { "CanonicalForm", "RawForm" },
                values: new object[] { "DynamoDB", "dynamo db" });

            migrationBuilder.UpdateData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0036-4000-a000-000000000000"),
                columns: new[] { "CanonicalForm", "RawForm" },
                values: new object[] { "Amazon EC2", "ec2" });

            migrationBuilder.UpdateData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0037-4000-a000-000000000000"),
                columns: new[] { "CanonicalForm", "RawForm" },
                values: new object[] { "Entity Framework", "ef" });

            migrationBuilder.UpdateData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0038-4000-a000-000000000000"),
                columns: new[] { "CanonicalForm", "RawForm" },
                values: new object[] { "Entity Framework Core", "ef core" });

            migrationBuilder.UpdateData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0039-4000-a000-000000000000"),
                columns: new[] { "CanonicalForm", "RawForm" },
                values: new object[] { "Elasticsearch", "elastic" });

            migrationBuilder.UpdateData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0040-4000-a000-000000000000"),
                columns: new[] { "CanonicalForm", "RawForm" },
                values: new object[] { "Entity Framework", "entityframework" });

            migrationBuilder.UpdateData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0041-4000-a000-000000000000"),
                columns: new[] { "CanonicalForm", "RawForm" },
                values: new object[] { "Entity Framework Core", "entityframeworkcore" });

            migrationBuilder.UpdateData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0042-4000-a000-000000000000"),
                columns: new[] { "CanonicalForm", "RawForm" },
                values: new object[] { "ETL", "etl tools" });

            migrationBuilder.UpdateData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0043-4000-a000-000000000000"),
                columns: new[] { "CanonicalForm", "RawForm" },
                values: new object[] { "ETL", "etl/elt" });

            migrationBuilder.UpdateData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0044-4000-a000-000000000000"),
                columns: new[] { "CanonicalForm", "RawForm" },
                values: new object[] { "ETL", "etltools" });

            migrationBuilder.UpdateData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0045-4000-a000-000000000000"),
                columns: new[] { "CanonicalForm", "RawForm" },
                values: new object[] { "Express", "express.js" });

            migrationBuilder.UpdateData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0046-4000-a000-000000000000"),
                columns: new[] { "CanonicalForm", "RawForm" },
                values: new object[] { "Express", "expressjs" });

            migrationBuilder.UpdateData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0047-4000-a000-000000000000"),
                columns: new[] { "CanonicalForm", "RawForm" },
                values: new object[] { "FastAPI", "fast api" });

            migrationBuilder.UpdateData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0048-4000-a000-000000000000"),
                columns: new[] { "CanonicalForm", "RawForm" },
                values: new object[] { "GitHub", "git hub" });

            migrationBuilder.UpdateData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0049-4000-a000-000000000000"),
                columns: new[] { "CanonicalForm", "RawForm" },
                values: new object[] { "GitHub Actions", "github actions" });

            migrationBuilder.UpdateData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0050-4000-a000-000000000000"),
                columns: new[] { "CanonicalForm", "RawForm" },
                values: new object[] { "GitHub Actions", "githubactions" });

            migrationBuilder.UpdateData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0051-4000-a000-000000000000"),
                columns: new[] { "CanonicalForm", "RawForm" },
                values: new object[] { "GCP", "google cloud" });

            migrationBuilder.UpdateData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0052-4000-a000-000000000000"),
                columns: new[] { "CanonicalForm", "RawForm" },
                values: new object[] { "GCP", "google cloud platform" });

            migrationBuilder.UpdateData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0053-4000-a000-000000000000"),
                columns: new[] { "CanonicalForm", "RawForm" },
                values: new object[] { "GCP", "googlecloud" });

            migrationBuilder.UpdateData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0054-4000-a000-000000000000"),
                columns: new[] { "CanonicalForm", "RawForm" },
                values: new object[] { "gRPC", "grpc" });

            migrationBuilder.UpdateData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0055-4000-a000-000000000000"),
                columns: new[] { "CanonicalForm", "RawForm" },
                values: new object[] { "Helm", "helm" });

            migrationBuilder.UpdateData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0056-4000-a000-000000000000"),
                columns: new[] { "CanonicalForm", "RawForm" },
                values: new object[] { "Hibernate", "hibernate" });

            migrationBuilder.UpdateData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0057-4000-a000-000000000000"),
                columns: new[] { "CanonicalForm", "RawForm" },
                values: new object[] { "Hibernate", "hibernate orm" });

            migrationBuilder.UpdateData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0058-4000-a000-000000000000"),
                columns: new[] { "CanonicalForm", "RawForm" },
                values: new object[] { "Hibernate", "hibernateorm" });

            migrationBuilder.UpdateData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0059-4000-a000-000000000000"),
                columns: new[] { "CanonicalForm", "RawForm" },
                values: new object[] { "Hugging Face", "hugging face" });

            migrationBuilder.UpdateData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0060-4000-a000-000000000000"),
                columns: new[] { "CanonicalForm", "RawForm" },
                values: new object[] { "J2EE", "j2ee" });

            migrationBuilder.UpdateData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0061-4000-a000-000000000000"),
                columns: new[] { "CanonicalForm", "RawForm" },
                values: new object[] { "Java", "java 11" });

            migrationBuilder.UpdateData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0062-4000-a000-000000000000"),
                columns: new[] { "CanonicalForm", "RawForm" },
                values: new object[] { "Java", "java 17" });

            migrationBuilder.UpdateData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0063-4000-a000-000000000000"),
                columns: new[] { "CanonicalForm", "RawForm" },
                values: new object[] { "Java", "java 21" });

            migrationBuilder.UpdateData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0064-4000-a000-000000000000"),
                columns: new[] { "CanonicalForm", "RawForm" },
                values: new object[] { "Java", "java 8" });

            migrationBuilder.UpdateData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0065-4000-a000-000000000000"),
                columns: new[] { "CanonicalForm", "RawForm" },
                values: new object[] { "J2EE", "java ee" });

            migrationBuilder.UpdateData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0066-4000-a000-000000000000"),
                columns: new[] { "CanonicalForm", "RawForm" },
                values: new object[] { "Java", "java11" });

            migrationBuilder.UpdateData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0067-4000-a000-000000000000"),
                columns: new[] { "CanonicalForm", "RawForm" },
                values: new object[] { "Java", "java17" });

            migrationBuilder.UpdateData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0068-4000-a000-000000000000"),
                columns: new[] { "CanonicalForm", "RawForm" },
                values: new object[] { "Java", "java21" });

            migrationBuilder.UpdateData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0069-4000-a000-000000000000"),
                columns: new[] { "CanonicalForm", "RawForm" },
                values: new object[] { "Java", "java8" });

            migrationBuilder.UpdateData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0070-4000-a000-000000000000"),
                columns: new[] { "CanonicalForm", "RawForm" },
                values: new object[] { "Jenkins", "jenkins ci" });

            migrationBuilder.UpdateData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0071-4000-a000-000000000000"),
                columns: new[] { "CanonicalForm", "RawForm" },
                values: new object[] { "JPA / Hibernate", "jpa" });

            migrationBuilder.UpdateData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0072-4000-a000-000000000000"),
                columns: new[] { "CanonicalForm", "RawForm" },
                values: new object[] { "Hibernate", "jpa/hibernate" });

            migrationBuilder.UpdateData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0073-4000-a000-000000000000"),
                columns: new[] { "CanonicalForm", "RawForm" },
                values: new object[] { "Hibernate", "jpahibernate" });

            migrationBuilder.UpdateData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0074-4000-a000-000000000000"),
                columns: new[] { "CanonicalForm", "RawForm" },
                values: new object[] { "JavaScript", "js" });

            migrationBuilder.UpdateData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0075-4000-a000-000000000000"),
                columns: new[] { "CanonicalForm", "RawForm" },
                values: new object[] { "Kubernetes", "k3s" });

            migrationBuilder.UpdateData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0076-4000-a000-000000000000"),
                columns: new[] { "CanonicalForm", "RawForm" },
                values: new object[] { "Kubernetes", "k8s" });

            migrationBuilder.UpdateData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0077-4000-a000-000000000000"),
                columns: new[] { "CanonicalForm", "RawForm" },
                values: new object[] { "Kubernetes", "kube" });

            migrationBuilder.UpdateData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0078-4000-a000-000000000000"),
                columns: new[] { "CanonicalForm", "RawForm" },
                values: new object[] { "LangChain", "lang chain" });

            migrationBuilder.UpdateData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0079-4000-a000-000000000000"),
                columns: new[] { "CanonicalForm", "RawForm" },
                values: new object[] { "Looker Studio", "looker studio" });

            migrationBuilder.UpdateData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0080-4000-a000-000000000000"),
                columns: new[] { "CanonicalForm", "RawForm" },
                values: new object[] { "Looker Studio", "lookerstudio" });

            migrationBuilder.UpdateData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0081-4000-a000-000000000000"),
                columns: new[] { "CanonicalForm", "RawForm" },
                values: new object[] { ".NET MAUI", "maui" });

            migrationBuilder.UpdateData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0082-4000-a000-000000000000"),
                columns: new[] { "CanonicalForm", "RawForm" },
                values: new object[] { "MongoDB", "mdb" });

            migrationBuilder.UpdateData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0083-4000-a000-000000000000"),
                columns: new[] { "CanonicalForm", "RawForm" },
                values: new object[] { "Azure", "microsoft azure" });

            migrationBuilder.UpdateData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0084-4000-a000-000000000000"),
                columns: new[] { "CanonicalForm", "RawForm" },
                values: new object[] { "SQL Server", "microsoft sql server" });

            migrationBuilder.UpdateData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0085-4000-a000-000000000000"),
                columns: new[] { "CanonicalForm", "RawForm" },
                values: new object[] { "MongoDB", "mongo" });

            migrationBuilder.UpdateData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0086-4000-a000-000000000000"),
                columns: new[] { "CanonicalForm", "RawForm" },
                values: new object[] { "SQL Server", "ms sql" });

            migrationBuilder.UpdateData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0087-4000-a000-000000000000"),
                columns: new[] { "CanonicalForm", "RawForm" },
                values: new object[] { "Power BI", "msbi" });

            migrationBuilder.UpdateData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0088-4000-a000-000000000000"),
                columns: new[] { "CanonicalForm", "RawForm" },
                values: new object[] { "SQL Server", "mssql" });

            migrationBuilder.UpdateData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0089-4000-a000-000000000000"),
                columns: new[] { "CanonicalForm", "RawForm" },
                values: new object[] { "NestJS", "nestjs" });

            migrationBuilder.UpdateData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0090-4000-a000-000000000000"),
                columns: new[] { "CanonicalForm", "RawForm" },
                values: new object[] { "Next.js", "nextjs" });

            migrationBuilder.UpdateData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0091-4000-a000-000000000000"),
                columns: new[] { "CanonicalForm", "RawForm" },
                values: new object[] { "Node.js", "node" });

            migrationBuilder.UpdateData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0092-4000-a000-000000000000"),
                columns: new[] { "CanonicalForm", "RawForm" },
                values: new object[] { "Node.js", "nodejs" });

            migrationBuilder.UpdateData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0093-4000-a000-000000000000"),
                columns: new[] { "CanonicalForm", "RawForm" },
                values: new object[] { "NoSQL", "nosql" });

            migrationBuilder.UpdateData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0094-4000-a000-000000000000"),
                columns: new[] { "CanonicalForm", "RawForm" },
                values: new object[] { "OpenAI", "open ai" });

            migrationBuilder.UpdateData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0095-4000-a000-000000000000"),
                columns: new[] { "CanonicalForm", "RawForm" },
                values: new object[] { "OpenTelemetry", "opentelemetry" });

            migrationBuilder.UpdateData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0096-4000-a000-000000000000"),
                columns: new[] { "CanonicalForm", "RawForm" },
                values: new object[] { "ORM", "orm" });

            migrationBuilder.UpdateData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0097-4000-a000-000000000000"),
                columns: new[] { "CanonicalForm", "RawForm" },
                values: new object[] { "OpenTelemetry", "otel" });

            migrationBuilder.UpdateData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0098-4000-a000-000000000000"),
                columns: new[] { "CanonicalForm", "RawForm" },
                values: new object[] { "PostgreSQL", "pgsql" });

            migrationBuilder.UpdateData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0099-4000-a000-000000000000"),
                columns: new[] { "CanonicalForm", "RawForm" },
                values: new object[] { "PostgreSQL", "postgre sql" });

            migrationBuilder.UpdateData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0100-4000-a000-000000000000"),
                columns: new[] { "CanonicalForm", "RawForm" },
                values: new object[] { "PostgreSQL", "postgres" });

            migrationBuilder.UpdateData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0101-4000-a000-000000000000"),
                columns: new[] { "CanonicalForm", "RawForm" },
                values: new object[] { "Power BI", "power bi desktop" });

            migrationBuilder.InsertData(
                table: "SkillSynonyms",
                columns: new[] { "Id", "CanonicalForm", "Category", "CreatedAt", "RawForm", "SeenCount", "Source", "UpdatedAt" },
                values: new object[,]
                {
                    { new Guid("20260418-0102-4000-a000-000000000000"), "Power BI", null, new DateTime(2026, 4, 18, 0, 0, 0, 0, DateTimeKind.Utc), "power-bi", 1, "seeded", new DateTime(2026, 4, 18, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("20260418-0103-4000-a000-000000000000"), "Power BI", null, new DateTime(2026, 4, 18, 0, 0, 0, 0, DateTimeKind.Utc), "powerbi", 1, "seeded", new DateTime(2026, 4, 18, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("20260418-0104-4000-a000-000000000000"), "Python", null, new DateTime(2026, 4, 18, 0, 0, 0, 0, DateTimeKind.Utc), "py", 1, "seeded", new DateTime(2026, 4, 18, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("20260418-0105-4000-a000-000000000000"), "PySpark", null, new DateTime(2026, 4, 18, 0, 0, 0, 0, DateTimeKind.Utc), "pyspark", 1, "seeded", new DateTime(2026, 4, 18, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("20260418-0106-4000-a000-000000000000"), "PyTorch", null, new DateTime(2026, 4, 18, 0, 0, 0, 0, DateTimeKind.Utc), "pytorch", 1, "seeded", new DateTime(2026, 4, 18, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("20260418-0107-4000-a000-000000000000"), "RabbitMQ", null, new DateTime(2026, 4, 18, 0, 0, 0, 0, DateTimeKind.Utc), "rabbit mq", 1, "seeded", new DateTime(2026, 4, 18, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("20260418-0108-4000-a000-000000000000"), "Amazon RDS", null, new DateTime(2026, 4, 18, 0, 0, 0, 0, DateTimeKind.Utc), "rds", 1, "seeded", new DateTime(2026, 4, 18, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("20260418-0109-4000-a000-000000000000"), "React", null, new DateTime(2026, 4, 18, 0, 0, 0, 0, DateTimeKind.Utc), "react.js", 1, "seeded", new DateTime(2026, 4, 18, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("20260418-0110-4000-a000-000000000000"), "React", null, new DateTime(2026, 4, 18, 0, 0, 0, 0, DateTimeKind.Utc), "reactjs", 1, "seeded", new DateTime(2026, 4, 18, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("20260418-0111-4000-a000-000000000000"), "Amazon Redshift", null, new DateTime(2026, 4, 18, 0, 0, 0, 0, DateTimeKind.Utc), "redshift", 1, "seeded", new DateTime(2026, 4, 18, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("20260418-0112-4000-a000-000000000000"), "Relational Databases", null, new DateTime(2026, 4, 18, 0, 0, 0, 0, DateTimeKind.Utc), "relational database", 1, "seeded", new DateTime(2026, 4, 18, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("20260418-0113-4000-a000-000000000000"), "Relational Databases", null, new DateTime(2026, 4, 18, 0, 0, 0, 0, DateTimeKind.Utc), "relationaldatabase", 1, "seeded", new DateTime(2026, 4, 18, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("20260418-0114-4000-a000-000000000000"), "Relational Databases", null, new DateTime(2026, 4, 18, 0, 0, 0, 0, DateTimeKind.Utc), "relationaldatabases", 1, "seeded", new DateTime(2026, 4, 18, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("20260418-0115-4000-a000-000000000000"), "REST API", null, new DateTime(2026, 4, 18, 0, 0, 0, 0, DateTimeKind.Utc), "rest", 1, "seeded", new DateTime(2026, 4, 18, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("20260418-0116-4000-a000-000000000000"), "REST API", null, new DateTime(2026, 4, 18, 0, 0, 0, 0, DateTimeKind.Utc), "restful", 1, "seeded", new DateTime(2026, 4, 18, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("20260418-0117-4000-a000-000000000000"), "REST API", null, new DateTime(2026, 4, 18, 0, 0, 0, 0, DateTimeKind.Utc), "restful api", 1, "seeded", new DateTime(2026, 4, 18, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("20260418-0118-4000-a000-000000000000"), "RabbitMQ", null, new DateTime(2026, 4, 18, 0, 0, 0, 0, DateTimeKind.Utc), "rmq", 1, "seeded", new DateTime(2026, 4, 18, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("20260418-0119-4000-a000-000000000000"), "Amazon S3", null, new DateTime(2026, 4, 18, 0, 0, 0, 0, DateTimeKind.Utc), "s3", 1, "seeded", new DateTime(2026, 4, 18, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("20260418-0120-4000-a000-000000000000"), "Semantic Kernel", null, new DateTime(2026, 4, 18, 0, 0, 0, 0, DateTimeKind.Utc), "semantic kernel", 1, "seeded", new DateTime(2026, 4, 18, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("20260418-0121-4000-a000-000000000000"), "Azure Service Bus", null, new DateTime(2026, 4, 18, 0, 0, 0, 0, DateTimeKind.Utc), "service bus", 1, "seeded", new DateTime(2026, 4, 18, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("20260418-0122-4000-a000-000000000000"), "SignalR", null, new DateTime(2026, 4, 18, 0, 0, 0, 0, DateTimeKind.Utc), "signalr", 1, "seeded", new DateTime(2026, 4, 18, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("20260418-0123-4000-a000-000000000000"), "scikit-learn", null, new DateTime(2026, 4, 18, 0, 0, 0, 0, DateTimeKind.Utc), "sk-learn", 1, "seeded", new DateTime(2026, 4, 18, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("20260418-0124-4000-a000-000000000000"), "scikit-learn", null, new DateTime(2026, 4, 18, 0, 0, 0, 0, DateTimeKind.Utc), "sklearn", 1, "seeded", new DateTime(2026, 4, 18, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("20260418-0125-4000-a000-000000000000"), "Amazon SNS", null, new DateTime(2026, 4, 18, 0, 0, 0, 0, DateTimeKind.Utc), "sns", 1, "seeded", new DateTime(2026, 4, 18, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("20260418-0126-4000-a000-000000000000"), "Spring Boot", null, new DateTime(2026, 4, 18, 0, 0, 0, 0, DateTimeKind.Utc), "spring", 1, "seeded", new DateTime(2026, 4, 18, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("20260418-0127-4000-a000-000000000000"), "Spring Boot", null, new DateTime(2026, 4, 18, 0, 0, 0, 0, DateTimeKind.Utc), "spring framework", 1, "seeded", new DateTime(2026, 4, 18, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("20260418-0128-4000-a000-000000000000"), "Spring Boot", null, new DateTime(2026, 4, 18, 0, 0, 0, 0, DateTimeKind.Utc), "spring mvc", 1, "seeded", new DateTime(2026, 4, 18, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("20260418-0129-4000-a000-000000000000"), "Spring Boot", null, new DateTime(2026, 4, 18, 0, 0, 0, 0, DateTimeKind.Utc), "spring-boot", 1, "seeded", new DateTime(2026, 4, 18, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("20260418-0130-4000-a000-000000000000"), "Spring Boot", null, new DateTime(2026, 4, 18, 0, 0, 0, 0, DateTimeKind.Utc), "springboot", 1, "seeded", new DateTime(2026, 4, 18, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("20260418-0131-4000-a000-000000000000"), "Amazon SQS", null, new DateTime(2026, 4, 18, 0, 0, 0, 0, DateTimeKind.Utc), "sqs", 1, "seeded", new DateTime(2026, 4, 18, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("20260418-0132-4000-a000-000000000000"), "TensorFlow", null, new DateTime(2026, 4, 18, 0, 0, 0, 0, DateTimeKind.Utc), "tensorflow", 1, "seeded", new DateTime(2026, 4, 18, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("20260418-0133-4000-a000-000000000000"), "Terraform", null, new DateTime(2026, 4, 18, 0, 0, 0, 0, DateTimeKind.Utc), "tf", 1, "seeded", new DateTime(2026, 4, 18, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("20260418-0134-4000-a000-000000000000"), "TypeScript", null, new DateTime(2026, 4, 18, 0, 0, 0, 0, DateTimeKind.Utc), "ts", 1, "seeded", new DateTime(2026, 4, 18, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("20260418-0135-4000-a000-000000000000"), "Vue.js", null, new DateTime(2026, 4, 18, 0, 0, 0, 0, DateTimeKind.Utc), "vue", 1, "seeded", new DateTime(2026, 4, 18, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("20260418-0136-4000-a000-000000000000"), "Vue.js", null, new DateTime(2026, 4, 18, 0, 0, 0, 0, DateTimeKind.Utc), "vuejs", 1, "seeded", new DateTime(2026, 4, 18, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("20260418-0137-4000-a000-000000000000"), "WCF", null, new DateTime(2026, 4, 18, 0, 0, 0, 0, DateTimeKind.Utc), "wcf", 1, "seeded", new DateTime(2026, 4, 18, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("20260418-0138-4000-a000-000000000000"), "WPF", null, new DateTime(2026, 4, 18, 0, 0, 0, 0, DateTimeKind.Utc), "wpf", 1, "seeded", new DateTime(2026, 4, 18, 0, 0, 0, 0, DateTimeKind.Utc) }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0102-4000-a000-000000000000"));

            migrationBuilder.DeleteData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0103-4000-a000-000000000000"));

            migrationBuilder.DeleteData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0104-4000-a000-000000000000"));

            migrationBuilder.DeleteData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0105-4000-a000-000000000000"));

            migrationBuilder.DeleteData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0106-4000-a000-000000000000"));

            migrationBuilder.DeleteData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0107-4000-a000-000000000000"));

            migrationBuilder.DeleteData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0108-4000-a000-000000000000"));

            migrationBuilder.DeleteData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0109-4000-a000-000000000000"));

            migrationBuilder.DeleteData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0110-4000-a000-000000000000"));

            migrationBuilder.DeleteData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0111-4000-a000-000000000000"));

            migrationBuilder.DeleteData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0112-4000-a000-000000000000"));

            migrationBuilder.DeleteData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0113-4000-a000-000000000000"));

            migrationBuilder.DeleteData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0114-4000-a000-000000000000"));

            migrationBuilder.DeleteData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0115-4000-a000-000000000000"));

            migrationBuilder.DeleteData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0116-4000-a000-000000000000"));

            migrationBuilder.DeleteData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0117-4000-a000-000000000000"));

            migrationBuilder.DeleteData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0118-4000-a000-000000000000"));

            migrationBuilder.DeleteData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0119-4000-a000-000000000000"));

            migrationBuilder.DeleteData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0120-4000-a000-000000000000"));

            migrationBuilder.DeleteData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0121-4000-a000-000000000000"));

            migrationBuilder.DeleteData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0122-4000-a000-000000000000"));

            migrationBuilder.DeleteData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0123-4000-a000-000000000000"));

            migrationBuilder.DeleteData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0124-4000-a000-000000000000"));

            migrationBuilder.DeleteData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0125-4000-a000-000000000000"));

            migrationBuilder.DeleteData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0126-4000-a000-000000000000"));

            migrationBuilder.DeleteData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0127-4000-a000-000000000000"));

            migrationBuilder.DeleteData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0128-4000-a000-000000000000"));

            migrationBuilder.DeleteData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0129-4000-a000-000000000000"));

            migrationBuilder.DeleteData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0130-4000-a000-000000000000"));

            migrationBuilder.DeleteData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0131-4000-a000-000000000000"));

            migrationBuilder.DeleteData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0132-4000-a000-000000000000"));

            migrationBuilder.DeleteData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0133-4000-a000-000000000000"));

            migrationBuilder.DeleteData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0134-4000-a000-000000000000"));

            migrationBuilder.DeleteData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0135-4000-a000-000000000000"));

            migrationBuilder.DeleteData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0136-4000-a000-000000000000"));

            migrationBuilder.DeleteData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0137-4000-a000-000000000000"));

            migrationBuilder.DeleteData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0138-4000-a000-000000000000"));

            migrationBuilder.UpdateData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0016-4000-a000-000000000000"),
                column: "RawForm",
                value: "asp.net");

            migrationBuilder.UpdateData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0017-4000-a000-000000000000"),
                column: "RawForm",
                value: "asp.net mvc");

            migrationBuilder.UpdateData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0018-4000-a000-000000000000"),
                columns: new[] { "CanonicalForm", "RawForm" },
                values: new object[] { "SQS", "aws sqs" });

            migrationBuilder.UpdateData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0019-4000-a000-000000000000"),
                columns: new[] { "CanonicalForm", "RawForm" },
                values: new object[] { "Azure DevOps", "azure devops" });

            migrationBuilder.UpdateData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0020-4000-a000-000000000000"),
                columns: new[] { "CanonicalForm", "RawForm" },
                values: new object[] { "BigQuery", "big query" });

            migrationBuilder.UpdateData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0021-4000-a000-000000000000"),
                columns: new[] { "CanonicalForm", "RawForm" },
                values: new object[] { "Blazor", "blazor" });

            migrationBuilder.UpdateData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0022-4000-a000-000000000000"),
                columns: new[] { "CanonicalForm", "RawForm" },
                values: new object[] { "C#", "c# .net" });

            migrationBuilder.UpdateData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0023-4000-a000-000000000000"),
                columns: new[] { "CanonicalForm", "RawForm" },
                values: new object[] { "CI/CD", "ci cd" });

            migrationBuilder.UpdateData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0024-4000-a000-000000000000"),
                columns: new[] { "CanonicalForm", "RawForm" },
                values: new object[] { "CI/CD", "ci/cd" });

            migrationBuilder.UpdateData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0025-4000-a000-000000000000"),
                columns: new[] { "CanonicalForm", "RawForm" },
                values: new object[] { "Cosmos DB", "cosmos" });

            migrationBuilder.UpdateData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0026-4000-a000-000000000000"),
                columns: new[] { "CanonicalForm", "RawForm" },
                values: new object[] { "Cosmos DB", "cosmos db" });

            migrationBuilder.UpdateData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0027-4000-a000-000000000000"),
                columns: new[] { "CanonicalForm", "RawForm" },
                values: new object[] { ".NET", "dotnet" });

            migrationBuilder.UpdateData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0028-4000-a000-000000000000"),
                columns: new[] { "CanonicalForm", "RawForm" },
                values: new object[] { "DynamoDB", "dynamo" });

            migrationBuilder.UpdateData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0029-4000-a000-000000000000"),
                columns: new[] { "CanonicalForm", "RawForm" },
                values: new object[] { "DynamoDB", "dynamo db" });

            migrationBuilder.UpdateData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0030-4000-a000-000000000000"),
                columns: new[] { "CanonicalForm", "RawForm" },
                values: new object[] { "Amazon EC2", "ec2" });

            migrationBuilder.UpdateData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0031-4000-a000-000000000000"),
                columns: new[] { "CanonicalForm", "RawForm" },
                values: new object[] { "Entity Framework", "ef" });

            migrationBuilder.UpdateData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0032-4000-a000-000000000000"),
                columns: new[] { "CanonicalForm", "RawForm" },
                values: new object[] { "Entity Framework Core", "ef core" });

            migrationBuilder.UpdateData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0033-4000-a000-000000000000"),
                columns: new[] { "CanonicalForm", "RawForm" },
                values: new object[] { "Elasticsearch", "elastic" });

            migrationBuilder.UpdateData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0034-4000-a000-000000000000"),
                columns: new[] { "CanonicalForm", "RawForm" },
                values: new object[] { "Express", "express.js" });

            migrationBuilder.UpdateData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0035-4000-a000-000000000000"),
                columns: new[] { "CanonicalForm", "RawForm" },
                values: new object[] { "Express", "expressjs" });

            migrationBuilder.UpdateData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0036-4000-a000-000000000000"),
                columns: new[] { "CanonicalForm", "RawForm" },
                values: new object[] { "FastAPI", "fast api" });

            migrationBuilder.UpdateData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0037-4000-a000-000000000000"),
                columns: new[] { "CanonicalForm", "RawForm" },
                values: new object[] { "GitHub", "git hub" });

            migrationBuilder.UpdateData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0038-4000-a000-000000000000"),
                columns: new[] { "CanonicalForm", "RawForm" },
                values: new object[] { "GitHub Actions", "github actions" });

            migrationBuilder.UpdateData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0039-4000-a000-000000000000"),
                columns: new[] { "CanonicalForm", "RawForm" },
                values: new object[] { "GCP", "google cloud" });

            migrationBuilder.UpdateData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0040-4000-a000-000000000000"),
                columns: new[] { "CanonicalForm", "RawForm" },
                values: new object[] { "GCP", "google cloud platform" });

            migrationBuilder.UpdateData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0041-4000-a000-000000000000"),
                columns: new[] { "CanonicalForm", "RawForm" },
                values: new object[] { "gRPC", "grpc" });

            migrationBuilder.UpdateData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0042-4000-a000-000000000000"),
                columns: new[] { "CanonicalForm", "RawForm" },
                values: new object[] { "Helm", "helm" });

            migrationBuilder.UpdateData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0043-4000-a000-000000000000"),
                columns: new[] { "CanonicalForm", "RawForm" },
                values: new object[] { "Hugging Face", "hugging face" });

            migrationBuilder.UpdateData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0044-4000-a000-000000000000"),
                columns: new[] { "CanonicalForm", "RawForm" },
                values: new object[] { "J2EE", "j2ee" });

            migrationBuilder.UpdateData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0045-4000-a000-000000000000"),
                columns: new[] { "CanonicalForm", "RawForm" },
                values: new object[] { "J2EE", "java ee" });

            migrationBuilder.UpdateData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0046-4000-a000-000000000000"),
                columns: new[] { "CanonicalForm", "RawForm" },
                values: new object[] { "Jenkins", "jenkins ci" });

            migrationBuilder.UpdateData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0047-4000-a000-000000000000"),
                columns: new[] { "CanonicalForm", "RawForm" },
                values: new object[] { "JPA / Hibernate", "jpa" });

            migrationBuilder.UpdateData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0048-4000-a000-000000000000"),
                columns: new[] { "CanonicalForm", "RawForm" },
                values: new object[] { "JavaScript", "js" });

            migrationBuilder.UpdateData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0049-4000-a000-000000000000"),
                columns: new[] { "CanonicalForm", "RawForm" },
                values: new object[] { "Kubernetes", "k3s" });

            migrationBuilder.UpdateData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0050-4000-a000-000000000000"),
                columns: new[] { "CanonicalForm", "RawForm" },
                values: new object[] { "Kubernetes", "k8s" });

            migrationBuilder.UpdateData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0051-4000-a000-000000000000"),
                columns: new[] { "CanonicalForm", "RawForm" },
                values: new object[] { "Kubernetes", "kube" });

            migrationBuilder.UpdateData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0052-4000-a000-000000000000"),
                columns: new[] { "CanonicalForm", "RawForm" },
                values: new object[] { "LangChain", "lang chain" });

            migrationBuilder.UpdateData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0053-4000-a000-000000000000"),
                columns: new[] { "CanonicalForm", "RawForm" },
                values: new object[] { ".NET MAUI", "maui" });

            migrationBuilder.UpdateData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0054-4000-a000-000000000000"),
                columns: new[] { "CanonicalForm", "RawForm" },
                values: new object[] { "MongoDB", "mdb" });

            migrationBuilder.UpdateData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0055-4000-a000-000000000000"),
                columns: new[] { "CanonicalForm", "RawForm" },
                values: new object[] { "Azure", "microsoft azure" });

            migrationBuilder.UpdateData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0056-4000-a000-000000000000"),
                columns: new[] { "CanonicalForm", "RawForm" },
                values: new object[] { "SQL Server", "microsoft sql server" });

            migrationBuilder.UpdateData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0057-4000-a000-000000000000"),
                columns: new[] { "CanonicalForm", "RawForm" },
                values: new object[] { "MongoDB", "mongo" });

            migrationBuilder.UpdateData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0058-4000-a000-000000000000"),
                columns: new[] { "CanonicalForm", "RawForm" },
                values: new object[] { "SQL Server", "ms sql" });

            migrationBuilder.UpdateData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0059-4000-a000-000000000000"),
                columns: new[] { "CanonicalForm", "RawForm" },
                values: new object[] { "SQL Server", "mssql" });

            migrationBuilder.UpdateData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0060-4000-a000-000000000000"),
                columns: new[] { "CanonicalForm", "RawForm" },
                values: new object[] { "NestJS", "nestjs" });

            migrationBuilder.UpdateData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0061-4000-a000-000000000000"),
                columns: new[] { "CanonicalForm", "RawForm" },
                values: new object[] { "Next.js", "nextjs" });

            migrationBuilder.UpdateData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0062-4000-a000-000000000000"),
                columns: new[] { "CanonicalForm", "RawForm" },
                values: new object[] { "Node.js", "node" });

            migrationBuilder.UpdateData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0063-4000-a000-000000000000"),
                columns: new[] { "CanonicalForm", "RawForm" },
                values: new object[] { "Node.js", "nodejs" });

            migrationBuilder.UpdateData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0064-4000-a000-000000000000"),
                columns: new[] { "CanonicalForm", "RawForm" },
                values: new object[] { "NoSQL", "nosql" });

            migrationBuilder.UpdateData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0065-4000-a000-000000000000"),
                columns: new[] { "CanonicalForm", "RawForm" },
                values: new object[] { "OpenAI", "open ai" });

            migrationBuilder.UpdateData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0066-4000-a000-000000000000"),
                columns: new[] { "CanonicalForm", "RawForm" },
                values: new object[] { "OpenTelemetry", "opentelemetry" });

            migrationBuilder.UpdateData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0067-4000-a000-000000000000"),
                columns: new[] { "CanonicalForm", "RawForm" },
                values: new object[] { "ORM", "orm" });

            migrationBuilder.UpdateData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0068-4000-a000-000000000000"),
                columns: new[] { "CanonicalForm", "RawForm" },
                values: new object[] { "OpenTelemetry", "otel" });

            migrationBuilder.UpdateData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0069-4000-a000-000000000000"),
                columns: new[] { "CanonicalForm", "RawForm" },
                values: new object[] { "PostgreSQL", "pgsql" });

            migrationBuilder.UpdateData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0070-4000-a000-000000000000"),
                columns: new[] { "CanonicalForm", "RawForm" },
                values: new object[] { "PostgreSQL", "postgre sql" });

            migrationBuilder.UpdateData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0071-4000-a000-000000000000"),
                columns: new[] { "CanonicalForm", "RawForm" },
                values: new object[] { "PostgreSQL", "postgres" });

            migrationBuilder.UpdateData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0072-4000-a000-000000000000"),
                columns: new[] { "CanonicalForm", "RawForm" },
                values: new object[] { "Python", "py" });

            migrationBuilder.UpdateData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0073-4000-a000-000000000000"),
                columns: new[] { "CanonicalForm", "RawForm" },
                values: new object[] { "PySpark", "pyspark" });

            migrationBuilder.UpdateData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0074-4000-a000-000000000000"),
                columns: new[] { "CanonicalForm", "RawForm" },
                values: new object[] { "PyTorch", "pytorch" });

            migrationBuilder.UpdateData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0075-4000-a000-000000000000"),
                columns: new[] { "CanonicalForm", "RawForm" },
                values: new object[] { "RabbitMQ", "rabbit mq" });

            migrationBuilder.UpdateData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0076-4000-a000-000000000000"),
                columns: new[] { "CanonicalForm", "RawForm" },
                values: new object[] { "Amazon RDS", "rds" });

            migrationBuilder.UpdateData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0077-4000-a000-000000000000"),
                columns: new[] { "CanonicalForm", "RawForm" },
                values: new object[] { "React", "react.js" });

            migrationBuilder.UpdateData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0078-4000-a000-000000000000"),
                columns: new[] { "CanonicalForm", "RawForm" },
                values: new object[] { "React", "reactjs" });

            migrationBuilder.UpdateData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0079-4000-a000-000000000000"),
                columns: new[] { "CanonicalForm", "RawForm" },
                values: new object[] { "Amazon Redshift", "redshift" });

            migrationBuilder.UpdateData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0080-4000-a000-000000000000"),
                columns: new[] { "CanonicalForm", "RawForm" },
                values: new object[] { "REST API", "rest" });

            migrationBuilder.UpdateData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0081-4000-a000-000000000000"),
                columns: new[] { "CanonicalForm", "RawForm" },
                values: new object[] { "REST API", "restful" });

            migrationBuilder.UpdateData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0082-4000-a000-000000000000"),
                columns: new[] { "CanonicalForm", "RawForm" },
                values: new object[] { "REST API", "restful api" });

            migrationBuilder.UpdateData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0083-4000-a000-000000000000"),
                columns: new[] { "CanonicalForm", "RawForm" },
                values: new object[] { "RabbitMQ", "rmq" });

            migrationBuilder.UpdateData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0084-4000-a000-000000000000"),
                columns: new[] { "CanonicalForm", "RawForm" },
                values: new object[] { "Amazon S3", "s3" });

            migrationBuilder.UpdateData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0085-4000-a000-000000000000"),
                columns: new[] { "CanonicalForm", "RawForm" },
                values: new object[] { "Semantic Kernel", "semantic kernel" });

            migrationBuilder.UpdateData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0086-4000-a000-000000000000"),
                columns: new[] { "CanonicalForm", "RawForm" },
                values: new object[] { "Azure Service Bus", "service bus" });

            migrationBuilder.UpdateData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0087-4000-a000-000000000000"),
                columns: new[] { "CanonicalForm", "RawForm" },
                values: new object[] { "SignalR", "signalr" });

            migrationBuilder.UpdateData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0088-4000-a000-000000000000"),
                columns: new[] { "CanonicalForm", "RawForm" },
                values: new object[] { "scikit-learn", "sk-learn" });

            migrationBuilder.UpdateData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0089-4000-a000-000000000000"),
                columns: new[] { "CanonicalForm", "RawForm" },
                values: new object[] { "scikit-learn", "sklearn" });

            migrationBuilder.UpdateData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0090-4000-a000-000000000000"),
                columns: new[] { "CanonicalForm", "RawForm" },
                values: new object[] { "Amazon SNS", "sns" });

            migrationBuilder.UpdateData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0091-4000-a000-000000000000"),
                columns: new[] { "CanonicalForm", "RawForm" },
                values: new object[] { "Spring Boot", "spring" });

            migrationBuilder.UpdateData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0092-4000-a000-000000000000"),
                columns: new[] { "CanonicalForm", "RawForm" },
                values: new object[] { "Spring Boot", "spring framework" });

            migrationBuilder.UpdateData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0093-4000-a000-000000000000"),
                columns: new[] { "CanonicalForm", "RawForm" },
                values: new object[] { "Spring Boot", "spring mvc" });

            migrationBuilder.UpdateData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0094-4000-a000-000000000000"),
                columns: new[] { "CanonicalForm", "RawForm" },
                values: new object[] { "Amazon SQS", "sqs" });

            migrationBuilder.UpdateData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0095-4000-a000-000000000000"),
                columns: new[] { "CanonicalForm", "RawForm" },
                values: new object[] { "TensorFlow", "tensorflow" });

            migrationBuilder.UpdateData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0096-4000-a000-000000000000"),
                columns: new[] { "CanonicalForm", "RawForm" },
                values: new object[] { "Terraform", "tf" });

            migrationBuilder.UpdateData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0097-4000-a000-000000000000"),
                columns: new[] { "CanonicalForm", "RawForm" },
                values: new object[] { "TypeScript", "ts" });

            migrationBuilder.UpdateData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0098-4000-a000-000000000000"),
                columns: new[] { "CanonicalForm", "RawForm" },
                values: new object[] { "Vue.js", "vue" });

            migrationBuilder.UpdateData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0099-4000-a000-000000000000"),
                columns: new[] { "CanonicalForm", "RawForm" },
                values: new object[] { "Vue.js", "vuejs" });

            migrationBuilder.UpdateData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0100-4000-a000-000000000000"),
                columns: new[] { "CanonicalForm", "RawForm" },
                values: new object[] { "WCF", "wcf" });

            migrationBuilder.UpdateData(
                table: "SkillSynonyms",
                keyColumn: "Id",
                keyValue: new Guid("20260418-0101-4000-a000-000000000000"),
                columns: new[] { "CanonicalForm", "RawForm" },
                values: new object[] { "WPF", "wpf" });
        }
    }
}
