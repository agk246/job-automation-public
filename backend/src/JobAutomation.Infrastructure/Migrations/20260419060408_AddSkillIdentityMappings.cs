using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace JobAutomation.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddSkillIdentityMappings : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0018-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "active directory", "azure ad" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0019-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "active directory", "enterprise auth" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0020-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "active directory", "identity" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0021-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "active directory", "ldap" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0022-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "active directory", "sso" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0023-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "activemq", "jms" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0024-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "activemq", "kafka" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0025-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "activemq", "messaging" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0026-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "activemq", "mq" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0027-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "activemq", "rabbitmq" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0028-4000-a000-000000000000"),
                column: "ResumeEquivalent",
                value: "data pipeline");

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0029-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "airflow", "etl" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0030-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "airflow", "orchestration" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0031-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "airflow", "prefect" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0032-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "airflow", "scheduling" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0033-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "airflow", "workflow" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0034-4000-a000-000000000000"),
                column: "ResumeEquivalent",
                value: "angularjs");

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0035-4000-a000-000000000000"),
                column: "ResumeEquivalent",
                value: "component");

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0036-4000-a000-000000000000"),
                column: "ResumeEquivalent",
                value: "javascript");

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0037-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "angular", "react" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0038-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "angular", "rxjs" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0039-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "angular", "spa" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0040-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "angular", "typescript" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0041-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "angular", "vue" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0042-4000-a000-000000000000"),
                column: "ResumeEquivalent",
                value: "automation");

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0043-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "ansible", "configuration" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0044-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "ansible", "devops" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0045-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "ansible", "iac" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0046-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "ansible", "puppet" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0047-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "ansible", "terraform" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0048-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "apache beam", "data pipeline" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0049-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "apache beam", "dataflow" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0050-4000-a000-000000000000"),
                column: "JobSkill",
                value: "apache beam");

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0051-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "apache beam", "flink" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0052-4000-a000-000000000000"),
                column: "JobSkill",
                value: "apache beam");

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0053-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "apache flink", "data engineering" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0054-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "apache flink", "data streaming" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0055-4000-a000-000000000000"),
                column: "JobSkill",
                value: "apache flink");

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0056-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "apache flink", "kafka" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0057-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "apache flink", "spark" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0058-4000-a000-000000000000"),
                column: "ResumeEquivalent",
                value: "data pipeline");

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0059-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "apache spark", "databricks" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0060-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "apache spark", "etl" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0061-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "apache spark", "flink" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0062-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "apache spark", "hadoop" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0063-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "apache spark", "pyspark" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0064-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "api gateway", "kong" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0065-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "api gateway", "microservices" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0066-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "api gateway", "nginx" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0067-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "api gateway", "ocelot" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0068-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "api gateway", "reverse proxy" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0069-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "argocd", "ci/cd" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0070-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "argocd", "devops" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0071-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "argocd", "flux" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0072-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "argocd", "gitops" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0073-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "argocd", "kubernetes" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0074-4000-a000-000000000000"),
                column: "JobSkill",
                value: "asp.net");

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0075-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "asp.net", "asp.net core" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0076-4000-a000-000000000000"),
                column: "JobSkill",
                value: "asp.net");

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0077-4000-a000-000000000000"),
                column: "JobSkill",
                value: "asp.net");

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0078-4000-a000-000000000000"),
                column: "JobSkill",
                value: "asp.net");

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0079-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "asp.net core", ".net core" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0080-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "asp.net core", "asp.net" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0081-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "asp.net core", "c#" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0082-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "asp.net core", "mvc" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0083-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "asp.net core", "web api" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0084-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "auth0", "identity server" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0085-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "auth0", "keycloak" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0086-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "auth0", "oauth2" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0087-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "auth0", "okta" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0088-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "auth0", "openid connect" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0089-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "auth0", "sso" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0090-4000-a000-000000000000"),
                column: "ResumeEquivalent",
                value: "azure");

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0091-4000-a000-000000000000"),
                column: "ResumeEquivalent",
                value: "cloud");

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0092-4000-a000-000000000000"),
                column: "ResumeEquivalent",
                value: "ec2");

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0093-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "aws", "ecs" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0094-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "aws", "eks" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0095-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "aws", "gcp" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0096-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "aws", "lambda" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0097-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "aws", "s3" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0098-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "aws", "terraform" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0099-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "aws lambda", "azure functions" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0100-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "aws lambda", "faas" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0101-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "aws lambda", "gcp cloud functions" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0102-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "aws lambda", "serverless" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0103-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "aws sqs", "kafka" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0104-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "aws sqs", "messaging" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0105-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "aws sqs", "pub-sub" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0106-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "aws sqs", "queue" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0107-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "aws sqs", "rabbitmq" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0108-4000-a000-000000000000"),
                column: "ResumeEquivalent",
                value: "aks");

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0109-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "azure", "aws" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0110-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "azure", "azure devops" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0111-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "azure", "azure functions" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0112-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "azure", "cloud" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0113-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "azure", "gcp" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0114-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "azure", "microsoft" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0115-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "azure ad", "active directory" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0116-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "azure ad", "entra" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0117-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "azure ad", "identity" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0118-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "azure ad", "oauth2" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0119-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "azure ad", "okta" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0120-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "azure ad", "saml 2.0" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0121-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "azure ad", "sso" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0122-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "azure blob storage", "azure" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0123-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "azure blob storage", "cloud storage" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0124-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "azure blob storage", "gcs" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0125-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "azure blob storage", "object storage" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0126-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "azure blob storage", "s3" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0127-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "azure devops", "ci/cd" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0128-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "azure devops", "devops" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0129-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "azure devops", "github actions" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0130-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "azure devops", "jenkins" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0131-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "azure devops", "pipelines" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0132-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "azure devops", "tfs" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0133-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "azure functions", "aws lambda" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0134-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "azure functions", "event-driven" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0135-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "azure functions", "faas" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0136-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "azure functions", "serverless" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0137-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "azure kubernetes service", "aws" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0138-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "azure kubernetes service", "container orchestration" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0139-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "azure kubernetes service", "eks" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0140-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "azure kubernetes service", "gke" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0141-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "azure kubernetes service", "kubernetes" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0142-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "azure openai", "ai" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0143-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "azure openai", "gpt" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0144-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "azure openai", "llm" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0145-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "azure openai", "openai" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0146-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "azure openai", "semantic kernel" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0147-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "azure service bus", "event hub" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0148-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "azure service bus", "kafka" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0149-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "azure service bus", "messaging" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0150-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "azure service bus", "pub-sub" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0151-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "azure service bus", "rabbitmq" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0152-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "azure sql", "azure" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0153-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "azure sql", "cloud database" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0154-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "azure sql", "rds" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0155-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "azure sql", "sql server" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0156-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "bigquery", "data warehouse" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0157-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "bigquery", "gcp" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0158-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "bigquery", "redshift" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0159-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "bigquery", "snowflake" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0160-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "bigquery", "sql" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0161-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "blazor", "angular" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0162-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "blazor", "c#" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0163-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "blazor", "frontend" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0164-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "blazor", "react" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0165-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "blazor", "spa" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0166-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "blazor", "wasm" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0167-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "bootstrap", "css" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0168-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "bootstrap", "frontend" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0169-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "bootstrap", "material ui" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0170-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "bootstrap", "styling" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0171-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "bootstrap", "tailwind css" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0172-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "cassandra", "database" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0173-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "cassandra", "distributed" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0174-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "cassandra", "nosql" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0175-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "cassandra", "scylladb" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0176-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "cassandra", "wide-column" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0177-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "celery", "background jobs" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0178-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "celery", "rabbitmq" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0179-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "celery", "task queue" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0180-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "celery", "worker" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0181-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "clean architecture", "cqrs" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0182-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "clean architecture", "ddd" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0183-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "clean architecture", "hexagonal" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0184-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "clean architecture", "onion architecture" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0185-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "clean architecture", "separation of concerns" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0186-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "clean architecture", "solid" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0187-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "cloudflare", "cdn" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0188-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "cloudflare", "cloud" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0189-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "cloudflare", "edge computing" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0190-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "cloudflare", "networking" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0191-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "cloudformation", "aws" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0192-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "cloudformation", "bicep" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0193-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "cloudformation", "iac" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0194-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "cloudformation", "infrastructure" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0195-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "cloudformation", "terraform" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0196-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "cloudwatch", "datadog" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0197-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "cloudwatch", "logging" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0198-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "cloudwatch", "monitoring" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0199-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "cloudwatch", "observability" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0200-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "cloudwatch", "prometheus" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0201-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "confluence", "collaboration" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0202-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "confluence", "documentation" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0203-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "confluence", "notion" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0204-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "confluence", "sharepoint" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0205-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "confluence", "wiki" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0206-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "cosmos db", "azure" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0207-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "cosmos db", "document db" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0208-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "cosmos db", "dynamodb" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0209-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "cosmos db", "mongodb" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0210-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "cosmos db", "nosql" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0211-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "cqrs", "clean architecture" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0212-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "cqrs", "command pattern" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0213-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "cqrs", "event sourcing" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0214-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "cqrs", "mediator" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0215-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "cqrs", "mediatr" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0216-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "css", "bootstrap" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0217-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "css", "frontend" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0218-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "css", "material ui" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0219-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "css", "sass" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0220-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "css", "scss" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0221-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "css", "styled components" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0222-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "css", "tailwind" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0223-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "cypress", "automation" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0224-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "cypress", "e2e" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0225-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "cypress", "playwright" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0226-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "cypress", "selenium" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0227-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "cypress", "testing" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0228-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "dapper", "ado.net" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0229-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "dapper", "ef core" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0230-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "dapper", "entity framework" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0231-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "dapper", "micro-orm" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0232-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "dapper", "orm" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0233-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "dapper", "sql" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0234-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "data lake", "adls" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0235-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "data lake", "data engineering" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0236-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "data lake", "databricks" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0237-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "data lake", "delta lake" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0238-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "data lake", "s3" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0239-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "data warehouse", "bigquery" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0240-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "data warehouse", "data engineering" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0241-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "data warehouse", "redshift" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0242-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "data warehouse", "snowflake" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0243-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "data warehouse", "sql" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0244-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "databricks", "azure" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0245-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "databricks", "data engineering" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0246-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "databricks", "delta lake" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0247-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "databricks", "etl" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0248-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "databricks", "pyspark" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0249-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "databricks", "spark" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0250-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "datadog", "grafana" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0251-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "datadog", "monitoring" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0252-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "datadog", "new relic" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0253-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "datadog", "observability" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0254-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "datadog", "prometheus" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0255-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "dbt", "data engineering" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0256-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "dbt", "data pipeline" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0257-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "dbt", "etl" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0258-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "dbt", "sql" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0259-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "dbt", "transformation" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0260-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "ddd", "aggregate" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0261-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "ddd", "bounded context" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0262-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "ddd", "clean architecture" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0263-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "ddd", "domain-driven design" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0264-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "ddd", "value object" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0265-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "delta lake", "data engineering" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0266-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "delta lake", "data lake" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0267-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "delta lake", "databricks" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0268-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "delta lake", "spark" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0269-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "devsecops", "devops" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0270-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "devsecops", "owasp" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0271-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "devsecops", "security" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0272-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "devsecops", "snyk" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0273-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "devsecops", "vulnerability scanning" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0274-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "django", "fastapi" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0275-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "django", "flask" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0276-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "django", "mvc" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0277-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "django", "orm" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0278-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "django", "python" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0279-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "docker", "compose" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0280-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "docker", "container" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0281-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "docker", "devops" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0282-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "docker", "kubernetes" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0283-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "docker", "podman" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0284-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "docker", "virtualization" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0285-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "dynamics 365", "crm" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0286-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "dynamics 365", "erp" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0287-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "dynamics 365", "microsoft" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0288-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "dynamics 365", "power platform" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0289-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "dynamics 365", "salesforce" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0290-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "dynamodb", "aws" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0291-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "dynamodb", "cosmos db" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0292-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "dynamodb", "document db" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0293-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "dynamodb", "mongodb" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0294-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "dynamodb", "nosql" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0295-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "ec2", "aws" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0296-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "ec2", "azure vm" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0297-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "ec2", "cloud compute" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0298-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "ec2", "gcp compute" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0299-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "ec2", "virtual machine" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0300-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "ec2", "vm" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0301-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "ecs", "aws" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0302-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "ecs", "container" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0303-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "ecs", "docker" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0304-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "ecs", "fargate" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0305-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "ecs", "kubernetes" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0306-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "ef core", "dapper" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0307-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "ef core", "database" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0308-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "ef core", "entity framework" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0309-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "ef core", "linq" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0310-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "ef core", "orm" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0311-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "ef core", "sql" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0312-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "ejb", "dependency injection" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0313-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "ejb", "j2ee" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0314-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "ejb", "java" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0315-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "ejb", "java ee" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0316-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "ejb", "spring" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0317-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "ejb", "spring boot" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0318-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "eks", "aks" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0319-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "eks", "aws" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0320-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "eks", "container orchestration" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0321-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "eks", "gke" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0322-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "eks", "kubernetes" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0323-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "elasticsearch", "full-text" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0324-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "elasticsearch", "kibana" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0325-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "elasticsearch", "logging" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0326-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "elasticsearch", "opensearch" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0327-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "elasticsearch", "search" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0328-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "elasticsearch", "solr" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0329-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "elixir", "backend" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0330-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "elixir", "concurrent" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0331-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "elixir", "erlang" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0332-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "elixir", "functional" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0333-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "elixir", "phoenix" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0334-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "entity framework", "ado.net" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0335-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "entity framework", "dapper" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0336-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "entity framework", "ef core" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0337-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "entity framework", "linq" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0338-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "entity framework", "orm" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0339-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "entity framework", "sql" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0340-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "entra", "active directory" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0341-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "entra", "azure ad" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0342-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "entra", "identity" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0343-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "entra", "microsoft entra" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0344-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "entra", "sso" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0345-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "etl", "airflow" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0346-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "etl", "data pipeline" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0347-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "etl", "dbt" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0348-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "etl", "ingestion" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0349-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "etl", "integration" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0350-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "etl", "ssis" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0351-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "etl", "transformation" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0352-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "event sourcing", "cqrs" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0353-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "event sourcing", "domain events" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0354-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "event sourcing", "event-driven" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0355-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "event sourcing", "mediatr" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0356-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "event sourcing", "outbox pattern" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0357-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "express", "backend" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0358-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "express", "fastapi" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0359-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "express", "flask" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0360-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "express", "node.js" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0361-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "express", "rest api" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0362-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "fastapi", "async" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0363-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "fastapi", "django" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0364-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "fastapi", "flask" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0365-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "fastapi", "python" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0366-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "fastapi", "rest api" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0367-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "financial reporting", "accounting" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0368-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "financial reporting", "gaap" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0369-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "financial reporting", "ifrs" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0370-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "financial reporting", "power bi" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0371-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "financial reporting", "reconciliation" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0372-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "firebase", "auth" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0373-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "firebase", "aws" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0374-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "firebase", "azure" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0375-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "firebase", "nosql" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0376-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "firebase", "real-time database" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0377-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "flask", "django" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0378-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "flask", "fastapi" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0379-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "flask", "python" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0380-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "flask", "rest api" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0381-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "flask", "web framework" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0382-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "flutter", "cross-platform" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0383-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "flutter", "dart" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0384-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "flutter", "mobile" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0385-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "flutter", "react native" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0386-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "gcp", "aws" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0387-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "gcp", "azure" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0388-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "gcp", "bigquery" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0389-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "gcp", "cloud" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0390-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "gcp", "firebase" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0391-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "gcp", "gke" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0392-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "gcp", "kubernetes" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0393-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "git", "bitbucket" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0394-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "git", "github" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0395-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "git", "gitlab" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0396-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "git", "source control" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0397-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "git", "version control" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0398-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "github actions", "azure devops" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0399-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "github actions", "ci/cd" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0400-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "github actions", "devops" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0401-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "github actions", "gitlab ci" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0402-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "github actions", "jenkins" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0403-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "gitlab ci", "ci/cd" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0404-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "gitlab ci", "devops" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0405-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "gitlab ci", "github actions" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0406-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "gitlab ci", "jenkins" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0407-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "gitlab ci", "pipeline" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0408-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "go", ".net" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0409-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "go", "api" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0410-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "go", "c#" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0411-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "go", "concurrent" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0412-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "go", "microservices" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0413-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "go", "rust" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0414-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "gradle", "build tool" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0415-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "gradle", "dependency management" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0416-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "gradle", "maven" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0417-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "grafana", "datadog" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0418-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "grafana", "kibana" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0419-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "grafana", "monitoring" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0420-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "grafana", "observability" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0421-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "grafana", "prometheus" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0422-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "graphql", "api" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0423-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "graphql", "hasura" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0424-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "graphql", "odata" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0425-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "graphql", "query language" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0426-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "graphql", "rest api" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0427-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "grpc", "microservices" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0428-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "grpc", "protobuf" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0429-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "grpc", "rest api" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0430-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "grpc", "rpc" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0431-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "grpc", "thrift" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0432-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "hangfire", "background jobs" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0433-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "hangfire", "quartz" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0434-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "hangfire", "scheduler" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0435-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "hangfire", "worker service" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0436-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "helm", "container" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0437-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "helm", "devops" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0438-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "helm", "k8s" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0439-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "helm", "kubernetes" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0440-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "helm", "kustomize" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0441-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "hibernate", "database" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0442-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "hibernate", "entity framework" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0443-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "hibernate", "jpa" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0444-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "hibernate", "orm" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0445-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "hibernate", "sql" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0446-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "htmx", "ajax" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0447-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "htmx", "frontend" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0448-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "htmx", "javascript" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0449-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "htmx", "jquery" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0450-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "hugging face", "llm" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0451-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "hugging face", "ml" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0452-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "hugging face", "nlp" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0453-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "hugging face", "pytorch" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0454-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "hugging face", "transformers" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0455-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "ibm mq", "activemq" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0456-4000-a000-000000000000"),
                column: "JobSkill",
                value: "ibm mq");

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0457-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "ibm mq", "kafka" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0458-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "ibm mq", "messaging" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0459-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "ibm mq", "mq" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0460-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "ibm mq", "rabbitmq" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0461-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "identity server", "auth0" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0462-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "identity server", "keycloak" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0463-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "identity server", "oauth2" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0464-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "identity server", "okta" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0465-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "identity server", "openid connect" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0466-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "identity server", "sso" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0467-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "j2ee", "cdi" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0468-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "j2ee", "ejb" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0469-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "j2ee", "hibernate" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0470-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "j2ee", "jakarta ee" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0471-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "j2ee", "java" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0472-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "j2ee", "java ee" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0473-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "j2ee", "java enterprise" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0474-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "j2ee", "jax-rs" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0475-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "j2ee", "jms" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0476-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "j2ee", "jpa" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0477-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "j2ee", "jsp" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0478-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "j2ee", "servlet" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0479-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "j2ee", "spring" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0480-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "j2ee", "spring boot" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0481-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "jakarta ee", "hibernate" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0482-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "jakarta ee", "j2ee" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0483-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "jakarta ee", "java" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0484-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "jakarta ee", "java ee" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0485-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "jakarta ee", "jpa" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0486-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "jakarta ee", "microprofile" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0487-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "jakarta ee", "spring" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0488-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "jakarta ee", "spring boot" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0489-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "java", ".net" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0490-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "java", "c#" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0491-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "java", "jvm" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0492-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "java", "kotlin" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0493-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "java", "scala" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0494-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "java", "spring" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0495-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "java ee", "ejb" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0496-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "java ee", "hibernate" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0497-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "java ee", "j2ee" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0498-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "java ee", "jakarta ee" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0499-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "java ee", "java" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0500-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "java ee", "jms" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0501-4000-a000-000000000000"),
                column: "JobSkill",
                value: "java ee");

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0502-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "java ee", "servlet" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0503-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "java ee", "spring" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0504-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "java ee", "spring boot" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0505-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "jax-rs", "j2ee" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0506-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "jax-rs", "java" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0507-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "jax-rs", "jersey" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0508-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "jax-rs", "rest api" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0509-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "jax-rs", "restful" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0510-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "jax-rs", "spring mvc" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0511-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "jboss", "application server" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0512-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "jboss", "j2ee" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0513-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "jboss", "java" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0514-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "jboss", "spring boot" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0515-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "jboss", "wildfly" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0516-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "jdbc", "connection pool" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0517-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "jdbc", "database" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0518-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "jdbc", "datasource" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0519-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "jdbc", "hibernate" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0520-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "jdbc", "jpa" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0521-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "jdbc", "sql" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0522-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "jenkins", "azure devops" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0523-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "jenkins", "ci/cd" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0524-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "jenkins", "devops" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0525-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "jenkins", "github actions" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0526-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "jenkins", "pipeline" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0527-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "jenkins", "teamcity" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0528-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "jest", "jasmine" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0529-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "jest", "javascript testing" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0530-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "jest", "mocha" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0531-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "jest", "vitest" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0532-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "jest", "xunit" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0533-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "jira", "agile" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0534-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "jira", "azure devops" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0535-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "jira", "linear" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0536-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "jira", "project management" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0537-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "jira", "trello" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0538-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "jms", "activemq" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0539-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "jms", "ibm mq" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0540-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "jms", "java messaging" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0541-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "jms", "kafka" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0542-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "jms", "messaging" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0543-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "jms", "rabbitmq" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0544-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "jpa", "database" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0545-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "jpa", "entity framework" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0546-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "jpa", "hibernate" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0547-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "jpa", "orm" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0548-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "jquery", "ajax" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0549-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "jquery", "frontend" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0550-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "jquery", "javascript" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0551-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "jquery", "typescript" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0552-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "jsp", "j2ee" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0553-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "jsp", "java" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0554-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "jsp", "spring mvc" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0555-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "jsp", "template engine" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0556-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "jsp", "thymeleaf" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0557-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "jupyter", "analytics" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0558-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "jupyter", "data engineering" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0559-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "jupyter", "data science" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0560-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "jupyter", "notebook" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0561-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "jupyter", "python" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0562-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "jwt", "authentication" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0563-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "jwt", "bearer token" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0564-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "jwt", "identity" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0565-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "jwt", "oauth 2.0" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0566-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "jwt", "oauth2" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0567-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "jwt", "oidc" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0568-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "jwt", "openid" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0569-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "jwt", "session" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0570-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "kafka", "azure service bus" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0571-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "kafka", "event hub" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0572-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "kafka", "event-driven" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0573-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "kafka", "messaging" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0574-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "kafka", "nats" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0575-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "kafka", "pub-sub" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0576-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "kafka", "rabbitmq" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0577-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "kanban", "agile" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0578-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "kanban", "jira" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0579-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "kanban", "lean" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0580-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "kanban", "scrum" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0581-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "kanban", "workflow" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0582-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "keras", "deep learning" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0583-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "keras", "ml" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0584-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "keras", "python" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0585-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "keras", "pytorch" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0586-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "keras", "tensorflow" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0587-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "keycloak", "auth0" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0588-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "keycloak", "identity server" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0589-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "keycloak", "ldap" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0590-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "keycloak", "oauth2" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0591-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "keycloak", "okta" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0592-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "keycloak", "openid connect" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0593-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "keycloak", "sso" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0594-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "kotlin", "android" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0595-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "kotlin", "c#" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0596-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "kotlin", "java" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0597-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "kotlin", "jvm" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0598-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "kotlin", "spring" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0599-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "kotlin android", "android" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0600-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "kotlin android", "java android" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0601-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "kotlin android", "mobile" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0602-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "kotlin android", "swift" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0603-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "kubernetes", "container" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0604-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "kubernetes", "devops" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0605-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "kubernetes", "docker" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0606-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "kubernetes", "helm" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0607-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "kubernetes", "k8s" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0608-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "kubernetes", "openshift" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0609-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "kubernetes", "orchestration" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0610-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "langchain", "llamaindex" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0611-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "langchain", "llm" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0612-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "langchain", "openai" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0613-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "langchain", "semantic kernel" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0614-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "ldap", "active directory" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0615-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "ldap", "azure ad" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0616-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "ldap", "enterprise auth" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0617-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "ldap", "identity" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0618-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "ldap", "saml" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0619-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "ldap", "sso" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0620-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "llamaindex", "langchain" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0621-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "llamaindex", "llm" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0622-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "llamaindex", "rag" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0623-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "llamaindex", "semantic kernel" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0624-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "llm", "ai" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0625-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "llm", "claude" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0626-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "llm", "generative ai" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0627-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "llm", "gpt" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0628-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "llm", "language model" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0629-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "llm", "openai" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0630-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "llm", "semantic kernel" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0631-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "looker", "dashboard" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0632-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "looker", "data visualization" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0633-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "looker", "power bi" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0634-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "looker", "tableau" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0635-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "machine learning", "ai" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0636-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "machine learning", "data science" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0637-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "machine learning", "ml" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0638-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "machine learning", "pytorch" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0639-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "machine learning", "sklearn" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0640-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "machine learning", "tensorflow" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0641-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "mariadb", "database" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0642-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "mariadb", "mysql" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0643-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "mariadb", "postgresql" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0644-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "mariadb", "rdbms" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0645-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "material ui", "angular material" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0646-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "material ui", "bootstrap" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0647-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "material ui", "css" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0648-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "material ui", "frontend" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0649-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "material ui", "react" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0650-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "material ui", "tailwind css" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0651-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "maui", ".net" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0652-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "maui", "c#" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0653-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "maui", "cross-platform" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0654-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "maui", "mobile" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0655-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "maui", "xamarin" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0656-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "maven", "build tool" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0657-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "maven", "dependency management" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0658-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "maven", "gradle" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0659-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "maven", "nuget" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0660-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "mediatr", "clean architecture" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0661-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "mediatr", "command pattern" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0662-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "mediatr", "cqrs" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0663-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "mediatr", "mediator" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0664-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "memcached", "cache" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0665-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "memcached", "caching" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0666-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "memcached", "in-memory" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0667-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "memcached", "redis" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0668-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "micronaut", "java" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0669-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "micronaut", "microservices" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0670-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "micronaut", "quarkus" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0671-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "micronaut", "spring boot" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0672-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "microservices", "api gateway" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0673-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "microservices", "clean architecture" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0674-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "microservices", "distributed systems" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0675-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "microservices", "service mesh" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0676-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "microservices", "soa" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0677-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "minimal api", "asp.net core" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0678-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "minimal api", "c#" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0679-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "minimal api", "rest api" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0680-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "minimal api", "web api" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0681-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "mongodb", "cosmos db" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0682-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "mongodb", "database" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0683-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "mongodb", "document db" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0684-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "mongodb", "dynamodb" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0685-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "mongodb", "json" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0686-4000-a000-000000000000"),
                column: "JobSkill",
                value: "mongodb");

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0687-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "moq", "fakeiteasy" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0688-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "moq", "mocking" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0689-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "moq", "nsubstitute" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0690-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "moq", "unit testing" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0691-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "mstest", "nunit" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0692-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "mstest", "tdd" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0693-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "mstest", "unit testing" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0694-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "mstest", "xunit" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0695-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "mysql", "database" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0696-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "mysql", "mariadb" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0697-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "mysql", "mssql" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0698-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "mysql", "postgresql" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0699-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "mysql", "rdbms" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0700-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "mysql", "sql server" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0701-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "nats", "event-driven" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0702-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "nats", "kafka" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0703-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "nats", "messaging" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0704-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "nats", "pub-sub" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0705-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "nats", "rabbitmq" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0706-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "neo4j", "arangodb" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0707-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "neo4j", "database" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0708-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "neo4j", "graph database" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0709-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "neo4j", "nosql" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0710-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "nestjs", "asp.net core" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0711-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "nestjs", "backend" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0712-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "nestjs", "microservices" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0713-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "nestjs", "node.js" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0714-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "nestjs", "typescript" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0715-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "next.js", "angular" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0716-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "next.js", "javascript" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0717-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "next.js", "node" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0718-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "next.js", "nuxt" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0719-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "next.js", "react" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0720-4000-a000-000000000000"),
                column: "JobSkill",
                value: "next.js");

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0721-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "nginx", "api gateway" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0722-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "nginx", "iis" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0723-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "nginx", "load balancer" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0724-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "nginx", "reverse proxy" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0725-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "nginx", "traefik" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0726-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "node.js", ".net core" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0727-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "node.js", "backend" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0728-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "node.js", "c#" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0729-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "node.js", "express" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0730-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "node.js", "javascript" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0731-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "node.js", "typescript" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0732-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "numpy", "data analysis" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0733-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "numpy", "machine learning" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0734-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "numpy", "pandas" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0735-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "numpy", "python" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0736-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "numpy", "scientific computing" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0737-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "nunit", "mstest" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0738-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "nunit", "tdd" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0739-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "nunit", "unit testing" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0740-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "nunit", "xunit" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0741-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "nuxt", "javascript" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0742-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "nuxt", "next.js" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0743-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "nuxt", "ssr" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0744-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "nuxt", "vue" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0745-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "oauth 2.0", "authentication" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0746-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "oauth 2.0", "identity" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0747-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "oauth 2.0", "jwt" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0748-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "oauth 2.0", "oauth2" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0749-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "oauth 2.0", "oidc" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0750-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "oauth 2.0", "openid connect" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0751-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "oauth 2.0", "sso" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0752-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "oauth2", "authentication" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0753-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "oauth2", "azure ad" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0754-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "oauth2", "identity server" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0755-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "oauth2", "jwt" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0756-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "oauth2", "keycloak" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0757-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "oauth2", "oidc" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0758-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "oauth2", "okta" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0759-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "oauth2", "openid connect" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0760-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "oauth2", "saml" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0761-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "oauth2", "sso" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0762-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "oidc", "authentication" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0763-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "oidc", "identity" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0764-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "oidc", "jwt" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0765-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "oidc", "oauth2" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0766-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "oidc", "openid connect" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0767-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "oidc", "sso" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0768-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "okta", "auth0" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0769-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "okta", "azure ad" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0770-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "okta", "identity server" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0771-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "okta", "keycloak" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0772-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "okta", "oauth2" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0773-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "okta", "saml 2.0" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0774-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "okta", "sso" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0775-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "openai", "ai service" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0776-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "openai", "azure openai" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0777-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "openai", "claude" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0778-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "openai", "gpt" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0779-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "openai", "llm" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0780-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "openai", "semantic kernel" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0781-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "openid connect", "authentication" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0782-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "openid connect", "identity" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0783-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "openid connect", "jwt" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0784-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "openid connect", "keycloak" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0785-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "openid connect", "oauth2" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0786-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "openid connect", "oidc" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0787-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "openid connect", "sso" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0788-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "opensearch", "elasticsearch" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0789-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "opensearch", "full-text" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0790-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "opensearch", "logging" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0791-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "opensearch", "search" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0792-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "oracle", "database" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0793-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "oracle", "oracle ebs" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0794-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "oracle", "pl/sql" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0795-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "oracle", "postgresql" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0796-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "oracle", "rdbms" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0797-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "oracle", "sql server" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0798-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "oracle ebs", "erp" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0799-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "oracle ebs", "financial modules" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0800-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "oracle ebs", "oracle" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0801-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "oracle ebs", "r12" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0802-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "oracle ebs", "sap" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0803-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "outbox pattern", "cqrs" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0804-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "outbox pattern", "event sourcing" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0805-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "outbox pattern", "eventual consistency" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0806-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "outbox pattern", "saga" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0807-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "owasp", "appsec" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0808-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "owasp", "devsecops" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0809-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "owasp", "penetration testing" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0810-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "owasp", "security" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0811-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "owasp", "vulnerability" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0812-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "pandas", "data analysis" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0813-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "pandas", "data engineering" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0814-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "pandas", "dataframe" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0815-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "pandas", "etl" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0816-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "pandas", "numpy" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0817-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "pandas", "python" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0818-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "php", "backend" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0819-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "php", "javascript" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0820-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "php", "laravel" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0821-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "php", "python" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0822-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "php", "symfony" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0823-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "pinecone", "embeddings" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0824-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "pinecone", "rag" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0825-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "pinecone", "similarity search" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0826-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "pinecone", "vector database" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0827-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "pinecone", "weaviate" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0828-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "playwright", "automation" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0829-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "playwright", "cypress" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0830-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "playwright", "e2e" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0831-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "playwright", "selenium" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0832-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "playwright", "testing" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0833-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "postgresql", "database" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0834-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "postgresql", "mssql" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0835-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "postgresql", "mysql" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0836-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "postgresql", "oracle" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0837-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "postgresql", "rdbms" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0838-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "postgresql", "sql" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0839-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "postgresql", "sql server" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0840-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "postgresql", "tsql" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0841-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "postman", "api testing" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0842-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "postman", "insomnia" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0843-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "postman", "rest client" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0844-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "postman", "swagger" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0845-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "power bi", "dashboard" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0846-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "power bi", "data visualization" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0847-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "power bi", "looker" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0848-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "power bi", "qlik" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0849-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "power bi", "reporting" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0850-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "power bi", "ssrs" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0851-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "power bi", "tableau" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0852-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "power platform", "dynamics 365" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0853-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "power platform", "microsoft" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0854-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "power platform", "power apps" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0855-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "power platform", "power automate" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0856-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "prefect", "airflow" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0857-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "prefect", "data pipeline" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0858-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "prefect", "orchestration" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0859-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "prefect", "workflow" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0860-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "prisma", "database" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0861-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "prisma", "entity framework" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0862-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "prisma", "node.js" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0863-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "prisma", "orm" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0864-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "prisma", "typescript" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0865-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "prometheus", "datadog" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0866-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "prometheus", "grafana" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0867-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "prometheus", "metrics" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0868-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "prometheus", "monitoring" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0869-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "prometheus", "observability" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0870-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "pulumi", "devops" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0871-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "pulumi", "iac" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0872-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "pulumi", "infrastructure" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0873-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "pulumi", "terraform" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0874-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "pydantic", "data validation" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0875-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "pydantic", "dto" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0876-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "pydantic", "schema" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0877-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "pydantic", "serialization" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0878-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "pyspark", "apache spark" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0879-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "pyspark", "data engineering" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0880-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "pyspark", "databricks" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0881-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "pyspark", "etl" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0882-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "pyspark", "python" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0883-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "pytest", "bdd" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0884-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "pytest", "python testing" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0885-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "pytest", "tdd" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0886-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "pytest", "unittest" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0887-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "python", ".net" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0888-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "python", "automation" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0889-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "python", "c#" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0890-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "python", "java" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0891-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "python", "linq" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0892-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "python", "powershell" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0893-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "python", "ruby" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0894-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "python", "scripting" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0895-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "pytorch", "ai" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0896-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "pytorch", "deep learning" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0897-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "pytorch", "keras" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0898-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "pytorch", "ml" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0899-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "pytorch", "tensorflow" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0900-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "quarkus", "j2ee" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0901-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "quarkus", "java" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0902-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "quarkus", "micronaut" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0903-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "quarkus", "microservices" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0904-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "quarkus", "spring boot" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0905-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "rabbitmq", "activemq" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0906-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "rabbitmq", "azure service bus" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0907-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "rabbitmq", "kafka" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0908-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "rabbitmq", "messaging" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0909-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "rabbitmq", "mq" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0910-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "rabbitmq", "pub-sub" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0911-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "rag", "embeddings" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0912-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "rag", "langchain" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0913-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "rag", "llm" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0914-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "rag", "semantic kernel" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0915-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "rag", "vector search" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0916-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "rds", "aws" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0917-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "rds", "managed database" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0918-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "rds", "mysql" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0919-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "rds", "postgresql" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0920-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "rds", "sql server" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0921-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "react", "angular" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0922-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "react", "component" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0923-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "react", "frontend" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0924-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "react", "javascript" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0925-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "react", "next.js" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0926-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "react", "spa" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0927-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "react", "svelte" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0928-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "react", "typescript" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0929-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "react", "vue" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0930-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "react native", "cross-platform" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0931-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "react native", "flutter" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0932-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "react native", "ionic" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0933-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "react native", "mobile" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0934-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "react native", "xamarin" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0935-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "reconciliation", "accounting" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0936-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "reconciliation", "audit" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0937-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "reconciliation", "financial reporting" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0938-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "reconciliation", "gaap" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0939-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "redis", "cache" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0940-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "redis", "caching" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0941-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "redis", "distributed cache" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0942-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "redis", "in-memory" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0943-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "redis", "memcached" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0944-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "redis", "nosql" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0945-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "redshift", "aws" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0946-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "redshift", "bigquery" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0947-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "redshift", "data warehouse" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0948-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "redshift", "snowflake" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0949-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "redshift", "sql" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0950-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "rest api", "graphql" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0951-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "rest api", "grpc" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0952-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "rest api", "odata" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0953-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "rest api", "restful" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0954-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "rest api", "web api" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0955-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "ruby", "c#" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0956-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "ruby", "python" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0957-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "ruby", "rails" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0958-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "ruby", "scripting" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0959-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "ruby", "sinatra" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0960-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "rust", "c#" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0961-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "rust", "concurrent" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0962-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "rust", "go" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0963-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "rust", "performance" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0964-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "rust", "systems programming" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0965-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "s3", "aws" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0966-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "s3", "azure blob" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0967-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "s3", "blob storage" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0968-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "s3", "cloud storage" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0969-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "s3", "gcs" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0970-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "s3", "object storage" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0971-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "saga pattern", "distributed transactions" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0972-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "saga pattern", "event-driven" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0973-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "saga pattern", "microservices" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0974-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "saga pattern", "outbox" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0975-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "salesforce", "crm" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0976-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "salesforce", "dynamics 365" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0977-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "salesforce", "enterprise" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0978-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "salesforce", "salesforce apex" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0979-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "saml", "enterprise auth" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0980-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "saml", "identity" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0981-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "saml", "ldap" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0982-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "saml", "oauth2" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0983-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "saml", "okta" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0984-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "saml", "saml 2.0" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0985-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "saml", "sso" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0986-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "saml 2.0", "azure ad" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0987-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "saml 2.0", "enterprise auth" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0988-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "saml 2.0", "oauth2" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0989-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "saml 2.0", "okta" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0990-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "saml 2.0", "saml" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0991-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "saml 2.0", "sso" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0992-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "sap", "business process" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0993-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "sap", "enterprise" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0994-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "sap", "erp" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0995-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "sap", "oracle ebs" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0996-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "sass", "css" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0997-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "sass", "frontend" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0998-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "sass", "scss" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0999-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "sass", "styling" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1000-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "sass", "tailwind" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1001-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "scala", "akka" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1002-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "scala", "c#" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1003-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "scala", "functional" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1004-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "scala", "java" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1005-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "scala", "jvm" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1006-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "scikit-learn", "data science" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1007-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "scikit-learn", "machine learning" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1008-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "scikit-learn", "ml" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1009-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "scikit-learn", "python" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1010-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "scikit-learn", "pytorch" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1011-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "scikit-learn", "tensorflow" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1012-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "scrum", "agile" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1013-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "scrum", "jira" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1014-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "scrum", "kanban" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1015-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "scrum", "project management" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1016-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "scrum", "safe" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1017-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "scrum", "sprint" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1018-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "scss", "css" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1019-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "scss", "frontend" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1020-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "scss", "sass" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1021-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "scss", "styling" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1022-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "selenium", "automation" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1023-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "selenium", "cypress" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1024-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "selenium", "e2e" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1025-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "selenium", "playwright" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1026-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "selenium", "ui test" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1027-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "semantic kernel", "ai service" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1028-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "semantic kernel", "langchain" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1029-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "semantic kernel", "llamaindex" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1030-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "semantic kernel", "llm" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1031-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "semantic kernel", "openai" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1032-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "service mesh", "istio" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1033-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "service mesh", "kubernetes" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1034-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "service mesh", "linkerd" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1035-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "service mesh", "microservices" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1036-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "servlet", "http" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1037-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "servlet", "j2ee" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1038-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "servlet", "java" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1039-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "servlet", "spring mvc" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1040-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "servlet", "tomcat" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1041-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "servlet", "web" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1042-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "sharepoint", "cms" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1043-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "sharepoint", "collaboration" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1044-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "sharepoint", "document management" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1045-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "sharepoint", "microsoft" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1046-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "signalr", "push notification" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1047-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "signalr", "real-time" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1048-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "signalr", "socket.io" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1049-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "signalr", "websocket" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1050-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "snowflake", "bigquery" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1051-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "snowflake", "data warehouse" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1052-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "snowflake", "redshift" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1053-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "snowflake", "sql" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1054-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "sns", "aws" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1055-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "sns", "kafka" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1056-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "sns", "messaging" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1057-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "sns", "notifications" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1058-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "sns", "pub-sub" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1059-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "snyk", "devsecops" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1060-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "snyk", "owasp" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1061-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "snyk", "security" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1062-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "snyk", "vulnerability scanning" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1063-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "spring", "dependency injection" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1064-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "spring", "j2ee" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1065-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "spring", "java" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1066-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "spring", "mvc" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1067-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "spring", "spring boot" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1068-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "spring boot", "j2ee" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1069-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "spring boot", "java" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1070-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "spring boot", "java ee" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1071-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "spring boot", "microservices" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1072-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "spring boot", "rest api" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1073-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "spring boot", "spring" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1074-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "spring boot", "spring mvc" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1075-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "spring security", "authentication" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1076-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "spring security", "authorization" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1077-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "spring security", "jwt" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1078-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "spring security", "oauth2" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1079-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "spring security", "security" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1080-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "sql server", "mssql" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1081-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "sql server", "mysql" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1082-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "sql server", "oracle" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1083-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "sql server", "postgresql" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1084-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "sql server", "rdbms" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1085-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "sql server", "tsql" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1086-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "sqlalchemy", "database" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1087-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "sqlalchemy", "entity framework" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1088-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "sqlalchemy", "hibernate" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1089-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "sqlalchemy", "orm" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1090-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "sqlalchemy", "python" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1091-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "sqlite", "database" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1092-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "sqlite", "embedded db" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1093-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "sqlite", "mysql" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1094-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "sqlite", "postgresql" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1095-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "sqs", "aws" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1096-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "sqs", "kafka" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1097-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "sqs", "messaging" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1098-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "sqs", "queue" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1099-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "sqs", "rabbitmq" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1100-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "ssis", "data pipeline" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1101-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "ssis", "etl" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1102-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "ssis", "integration" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1103-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "ssis", "sql server" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1104-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "ssl/tls", "certificate" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1105-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "ssl/tls", "encryption" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1106-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "ssl/tls", "https" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1107-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "ssl/tls", "security" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1108-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "ssl/tls", "tls" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1109-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "sso", "azure ad" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1110-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "sso", "identity" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1111-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "sso", "keycloak" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1112-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "sso", "ldap" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1113-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "sso", "oauth2" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1114-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "sso", "okta" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1115-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "sso", "openid connect" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1116-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "sso", "saml" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1117-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "ssrs", "crystal reports" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1118-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "ssrs", "data visualization" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1119-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "ssrs", "power bi" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1120-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "ssrs", "reporting" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1121-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "storybook", "angular" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1122-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "storybook", "component library" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1123-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "storybook", "design system" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1124-4000-a000-000000000000"),
                column: "JobSkill",
                value: "storybook");

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1125-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "storybook", "react" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1126-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "streamlit", "analytics" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1127-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "streamlit", "dashboard" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1128-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "streamlit", "data visualization" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1129-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "streamlit", "python" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1130-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "streamlit", "web app" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1131-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "svelte", "angular" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1132-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "svelte", "frontend" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1133-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "svelte", "javascript" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1134-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "svelte", "react" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1135-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "svelte", "vue" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1136-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "swift", "ios" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1137-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "swift", "kotlin" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1138-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "swift", "mobile" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1139-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "swift", "objective-c" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1140-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "tableau", "dashboard" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1141-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "tableau", "data visualization" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1142-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "tableau", "looker" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1143-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "tableau", "power bi" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1144-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "tableau", "reporting" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1145-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "tailwind css", "bootstrap" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1146-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "tailwind css", "css" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1147-4000-a000-000000000000"),
                column: "JobSkill",
                value: "tailwind css");

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1148-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "tailwind css", "material ui" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1149-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "tailwind css", "react" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1150-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "tailwind css", "styling" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1151-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "tensorflow", "ai" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1152-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "tensorflow", "deep learning" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1153-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "tensorflow", "keras" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1154-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "tensorflow", "ml" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1155-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "tensorflow", "pytorch" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1156-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "terraform", "ansible" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1157-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "terraform", "bicep" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1158-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "terraform", "cloud" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1159-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "terraform", "devops" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1160-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "terraform", "iac" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1161-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "terraform", "infrastructure" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1162-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "terraform", "pulumi" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1163-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "testcontainers", "database testing" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1164-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "testcontainers", "docker" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1165-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "testcontainers", "integration testing" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1166-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "tomcat", "embedded server" });

            migrationBuilder.InsertData(
                table: "SkillEquivalences",
                columns: new[] { "Id", "CreatedAt", "JobSkill", "ResumeEquivalent", "Source", "UpdatedAt" },
                values: new object[,]
                {
                    { new Guid("20260419-1167-4000-a000-000000000000"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "tomcat", "java", "seeded", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("20260419-1168-4000-a000-000000000000"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "tomcat", "servlet", "seeded", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("20260419-1169-4000-a000-000000000000"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "tomcat", "spring boot", "seeded", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("20260419-1170-4000-a000-000000000000"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "tomcat", "web server", "seeded", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("20260419-1171-4000-a000-000000000000"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "vault", "encryption", "seeded", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("20260419-1172-4000-a000-000000000000"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "vault", "hashicorp", "seeded", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("20260419-1173-4000-a000-000000000000"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "vault", "secrets management", "seeded", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("20260419-1174-4000-a000-000000000000"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "vault", "security", "seeded", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("20260419-1175-4000-a000-000000000000"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "vector database", "embeddings", "seeded", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("20260419-1176-4000-a000-000000000000"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "vector database", "pinecone", "seeded", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("20260419-1177-4000-a000-000000000000"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "vector database", "rag", "seeded", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("20260419-1178-4000-a000-000000000000"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "vector database", "similarity search", "seeded", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("20260419-1179-4000-a000-000000000000"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "vector database", "weaviate", "seeded", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("20260419-1180-4000-a000-000000000000"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "vite", "bundler", "seeded", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("20260419-1181-4000-a000-000000000000"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "vite", "frontend", "seeded", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("20260419-1182-4000-a000-000000000000"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "vite", "javascript", "seeded", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("20260419-1183-4000-a000-000000000000"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "vite", "rollup", "seeded", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("20260419-1184-4000-a000-000000000000"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "vite", "webpack", "seeded", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("20260419-1185-4000-a000-000000000000"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "vue", "angular", "seeded", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("20260419-1186-4000-a000-000000000000"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "vue", "component", "seeded", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("20260419-1187-4000-a000-000000000000"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "vue", "javascript", "seeded", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("20260419-1188-4000-a000-000000000000"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "vue", "nuxt", "seeded", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("20260419-1189-4000-a000-000000000000"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "vue", "react", "seeded", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("20260419-1190-4000-a000-000000000000"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "vue", "spa", "seeded", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("20260419-1191-4000-a000-000000000000"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "vue", "typescript", "seeded", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("20260419-1192-4000-a000-000000000000"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "web api", ".net core", "seeded", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("20260419-1193-4000-a000-000000000000"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "web api", "api", "seeded", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("20260419-1194-4000-a000-000000000000"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "web api", "c#", "seeded", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("20260419-1195-4000-a000-000000000000"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "web api", "endpoint", "seeded", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("20260419-1196-4000-a000-000000000000"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "web api", "minimal api", "seeded", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("20260419-1197-4000-a000-000000000000"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "web api", "rest api", "seeded", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("20260419-1198-4000-a000-000000000000"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "weblogic", "application server", "seeded", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("20260419-1199-4000-a000-000000000000"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "weblogic", "j2ee", "seeded", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("20260419-1200-4000-a000-000000000000"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "weblogic", "java", "seeded", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("20260419-1201-4000-a000-000000000000"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "weblogic", "jboss", "seeded", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("20260419-1202-4000-a000-000000000000"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "weblogic", "spring boot", "seeded", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("20260419-1203-4000-a000-000000000000"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "webpack", "bundler", "seeded", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("20260419-1204-4000-a000-000000000000"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "webpack", "frontend", "seeded", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("20260419-1205-4000-a000-000000000000"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "webpack", "javascript", "seeded", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("20260419-1206-4000-a000-000000000000"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "webpack", "rollup", "seeded", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("20260419-1207-4000-a000-000000000000"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "webpack", "vite", "seeded", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("20260419-1208-4000-a000-000000000000"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "wildfly", "application server", "seeded", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("20260419-1209-4000-a000-000000000000"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "wildfly", "j2ee", "seeded", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("20260419-1210-4000-a000-000000000000"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "wildfly", "java", "seeded", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("20260419-1211-4000-a000-000000000000"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "wildfly", "jboss", "seeded", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("20260419-1212-4000-a000-000000000000"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "wildfly", "spring boot", "seeded", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("20260419-1213-4000-a000-000000000000"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "xamarin", ".net", "seeded", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("20260419-1214-4000-a000-000000000000"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "xamarin", "c#", "seeded", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("20260419-1215-4000-a000-000000000000"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "xamarin", "maui", "seeded", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("20260419-1216-4000-a000-000000000000"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "xamarin", "mobile", "seeded", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("20260419-1217-4000-a000-000000000000"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "xamarin", "react native", "seeded", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("20260419-1218-4000-a000-000000000000"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "xunit", "bdd", "seeded", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("20260419-1219-4000-a000-000000000000"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "xunit", "jest", "seeded", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("20260419-1220-4000-a000-000000000000"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "xunit", "mstest", "seeded", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("20260419-1221-4000-a000-000000000000"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "xunit", "nunit", "seeded", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("20260419-1222-4000-a000-000000000000"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "xunit", "tdd", "seeded", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { new Guid("20260419-1223-4000-a000-000000000000"), new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "xunit", "unit testing", "seeded", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1167-4000-a000-000000000000"));

            migrationBuilder.DeleteData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1168-4000-a000-000000000000"));

            migrationBuilder.DeleteData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1169-4000-a000-000000000000"));

            migrationBuilder.DeleteData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1170-4000-a000-000000000000"));

            migrationBuilder.DeleteData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1171-4000-a000-000000000000"));

            migrationBuilder.DeleteData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1172-4000-a000-000000000000"));

            migrationBuilder.DeleteData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1173-4000-a000-000000000000"));

            migrationBuilder.DeleteData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1174-4000-a000-000000000000"));

            migrationBuilder.DeleteData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1175-4000-a000-000000000000"));

            migrationBuilder.DeleteData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1176-4000-a000-000000000000"));

            migrationBuilder.DeleteData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1177-4000-a000-000000000000"));

            migrationBuilder.DeleteData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1178-4000-a000-000000000000"));

            migrationBuilder.DeleteData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1179-4000-a000-000000000000"));

            migrationBuilder.DeleteData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1180-4000-a000-000000000000"));

            migrationBuilder.DeleteData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1181-4000-a000-000000000000"));

            migrationBuilder.DeleteData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1182-4000-a000-000000000000"));

            migrationBuilder.DeleteData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1183-4000-a000-000000000000"));

            migrationBuilder.DeleteData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1184-4000-a000-000000000000"));

            migrationBuilder.DeleteData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1185-4000-a000-000000000000"));

            migrationBuilder.DeleteData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1186-4000-a000-000000000000"));

            migrationBuilder.DeleteData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1187-4000-a000-000000000000"));

            migrationBuilder.DeleteData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1188-4000-a000-000000000000"));

            migrationBuilder.DeleteData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1189-4000-a000-000000000000"));

            migrationBuilder.DeleteData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1190-4000-a000-000000000000"));

            migrationBuilder.DeleteData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1191-4000-a000-000000000000"));

            migrationBuilder.DeleteData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1192-4000-a000-000000000000"));

            migrationBuilder.DeleteData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1193-4000-a000-000000000000"));

            migrationBuilder.DeleteData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1194-4000-a000-000000000000"));

            migrationBuilder.DeleteData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1195-4000-a000-000000000000"));

            migrationBuilder.DeleteData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1196-4000-a000-000000000000"));

            migrationBuilder.DeleteData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1197-4000-a000-000000000000"));

            migrationBuilder.DeleteData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1198-4000-a000-000000000000"));

            migrationBuilder.DeleteData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1199-4000-a000-000000000000"));

            migrationBuilder.DeleteData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1200-4000-a000-000000000000"));

            migrationBuilder.DeleteData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1201-4000-a000-000000000000"));

            migrationBuilder.DeleteData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1202-4000-a000-000000000000"));

            migrationBuilder.DeleteData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1203-4000-a000-000000000000"));

            migrationBuilder.DeleteData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1204-4000-a000-000000000000"));

            migrationBuilder.DeleteData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1205-4000-a000-000000000000"));

            migrationBuilder.DeleteData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1206-4000-a000-000000000000"));

            migrationBuilder.DeleteData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1207-4000-a000-000000000000"));

            migrationBuilder.DeleteData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1208-4000-a000-000000000000"));

            migrationBuilder.DeleteData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1209-4000-a000-000000000000"));

            migrationBuilder.DeleteData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1210-4000-a000-000000000000"));

            migrationBuilder.DeleteData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1211-4000-a000-000000000000"));

            migrationBuilder.DeleteData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1212-4000-a000-000000000000"));

            migrationBuilder.DeleteData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1213-4000-a000-000000000000"));

            migrationBuilder.DeleteData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1214-4000-a000-000000000000"));

            migrationBuilder.DeleteData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1215-4000-a000-000000000000"));

            migrationBuilder.DeleteData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1216-4000-a000-000000000000"));

            migrationBuilder.DeleteData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1217-4000-a000-000000000000"));

            migrationBuilder.DeleteData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1218-4000-a000-000000000000"));

            migrationBuilder.DeleteData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1219-4000-a000-000000000000"));

            migrationBuilder.DeleteData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1220-4000-a000-000000000000"));

            migrationBuilder.DeleteData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1221-4000-a000-000000000000"));

            migrationBuilder.DeleteData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1222-4000-a000-000000000000"));

            migrationBuilder.DeleteData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1223-4000-a000-000000000000"));

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0018-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "activemq", "jms" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0019-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "activemq", "kafka" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0020-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "activemq", "messaging" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0021-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "activemq", "mq" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0022-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "activemq", "rabbitmq" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0023-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "airflow", "data pipeline" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0024-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "airflow", "etl" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0025-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "airflow", "orchestration" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0026-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "airflow", "prefect" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0027-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "airflow", "scheduling" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0028-4000-a000-000000000000"),
                column: "ResumeEquivalent",
                value: "workflow");

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0029-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "angular", "angularjs" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0030-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "angular", "component" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0031-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "angular", "javascript" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0032-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "angular", "react" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0033-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "angular", "rxjs" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0034-4000-a000-000000000000"),
                column: "ResumeEquivalent",
                value: "spa");

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0035-4000-a000-000000000000"),
                column: "ResumeEquivalent",
                value: "typescript");

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0036-4000-a000-000000000000"),
                column: "ResumeEquivalent",
                value: "vue");

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0037-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "ansible", "automation" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0038-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "ansible", "configuration" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0039-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "ansible", "devops" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0040-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "ansible", "iac" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0041-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "ansible", "puppet" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0042-4000-a000-000000000000"),
                column: "ResumeEquivalent",
                value: "terraform");

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0043-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "apache beam", "data pipeline" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0044-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "apache beam", "dataflow" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0045-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "apache beam", "etl" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0046-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "apache beam", "flink" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0047-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "apache beam", "spark" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0048-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "apache flink", "data engineering" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0049-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "apache flink", "data streaming" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0050-4000-a000-000000000000"),
                column: "JobSkill",
                value: "apache flink");

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0051-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "apache flink", "kafka" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0052-4000-a000-000000000000"),
                column: "JobSkill",
                value: "apache flink");

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0053-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "apache spark", "data pipeline" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0054-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "apache spark", "databricks" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0055-4000-a000-000000000000"),
                column: "JobSkill",
                value: "apache spark");

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0056-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "apache spark", "flink" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0057-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "apache spark", "hadoop" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0058-4000-a000-000000000000"),
                column: "ResumeEquivalent",
                value: "pyspark");

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0059-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "api gateway", "kong" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0060-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "api gateway", "microservices" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0061-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "api gateway", "nginx" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0062-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "api gateway", "ocelot" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0063-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "api gateway", "reverse proxy" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0064-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "argocd", "ci/cd" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0065-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "argocd", "devops" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0066-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "argocd", "flux" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0067-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "argocd", "gitops" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0068-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "argocd", "kubernetes" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0069-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "asp.net", ".net core" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0070-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "asp.net", "asp.net core" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0071-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "asp.net", "c#" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0072-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "asp.net", "mvc" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0073-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "asp.net", "web api" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0074-4000-a000-000000000000"),
                column: "JobSkill",
                value: "asp.net core");

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0075-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "asp.net core", "asp.net" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0076-4000-a000-000000000000"),
                column: "JobSkill",
                value: "asp.net core");

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0077-4000-a000-000000000000"),
                column: "JobSkill",
                value: "asp.net core");

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0078-4000-a000-000000000000"),
                column: "JobSkill",
                value: "asp.net core");

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0079-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "auth0", "identity server" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0080-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "auth0", "keycloak" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0081-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "auth0", "oauth2" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0082-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "auth0", "openid connect" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0083-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "auth0", "sso" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0084-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "aws", "azure" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0085-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "aws", "cloud" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0086-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "aws", "ec2" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0087-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "aws", "ecs" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0088-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "aws", "eks" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0089-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "aws", "gcp" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0090-4000-a000-000000000000"),
                column: "ResumeEquivalent",
                value: "lambda");

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0091-4000-a000-000000000000"),
                column: "ResumeEquivalent",
                value: "s3");

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0092-4000-a000-000000000000"),
                column: "ResumeEquivalent",
                value: "terraform");

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0093-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "aws lambda", "azure functions" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0094-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "aws lambda", "faas" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0095-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "aws lambda", "gcp cloud functions" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0096-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "aws lambda", "serverless" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0097-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "aws sqs", "kafka" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0098-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "aws sqs", "messaging" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0099-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "aws sqs", "pub-sub" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0100-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "aws sqs", "queue" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0101-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "aws sqs", "rabbitmq" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0102-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "azure", "aks" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0103-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "azure", "aws" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0104-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "azure", "azure devops" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0105-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "azure", "azure functions" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0106-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "azure", "cloud" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0107-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "azure", "gcp" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0108-4000-a000-000000000000"),
                column: "ResumeEquivalent",
                value: "microsoft");

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0109-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "azure blob storage", "azure" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0110-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "azure blob storage", "cloud storage" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0111-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "azure blob storage", "gcs" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0112-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "azure blob storage", "object storage" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0113-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "azure blob storage", "s3" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0114-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "azure devops", "ci/cd" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0115-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "azure devops", "devops" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0116-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "azure devops", "github actions" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0117-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "azure devops", "jenkins" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0118-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "azure devops", "pipelines" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0119-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "azure devops", "tfs" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0120-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "azure functions", "aws lambda" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0121-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "azure functions", "event-driven" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0122-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "azure functions", "faas" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0123-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "azure functions", "serverless" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0124-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "azure kubernetes service", "aws" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0125-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "azure kubernetes service", "container orchestration" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0126-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "azure kubernetes service", "eks" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0127-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "azure kubernetes service", "gke" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0128-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "azure kubernetes service", "kubernetes" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0129-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "azure openai", "ai" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0130-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "azure openai", "gpt" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0131-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "azure openai", "llm" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0132-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "azure openai", "openai" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0133-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "azure openai", "semantic kernel" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0134-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "azure service bus", "event hub" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0135-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "azure service bus", "kafka" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0136-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "azure service bus", "messaging" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0137-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "azure service bus", "pub-sub" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0138-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "azure service bus", "rabbitmq" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0139-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "azure sql", "azure" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0140-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "azure sql", "cloud database" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0141-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "azure sql", "rds" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0142-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "azure sql", "sql server" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0143-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "bigquery", "data warehouse" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0144-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "bigquery", "gcp" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0145-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "bigquery", "redshift" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0146-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "bigquery", "snowflake" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0147-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "bigquery", "sql" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0148-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "blazor", "angular" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0149-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "blazor", "c#" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0150-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "blazor", "frontend" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0151-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "blazor", "react" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0152-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "blazor", "spa" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0153-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "blazor", "wasm" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0154-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "bootstrap", "css" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0155-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "bootstrap", "frontend" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0156-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "bootstrap", "material ui" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0157-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "bootstrap", "styling" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0158-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "bootstrap", "tailwind css" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0159-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "cassandra", "database" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0160-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "cassandra", "distributed" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0161-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "cassandra", "nosql" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0162-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "cassandra", "scylladb" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0163-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "cassandra", "wide-column" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0164-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "celery", "background jobs" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0165-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "celery", "rabbitmq" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0166-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "celery", "task queue" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0167-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "celery", "worker" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0168-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "clean architecture", "cqrs" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0169-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "clean architecture", "ddd" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0170-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "clean architecture", "hexagonal" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0171-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "clean architecture", "onion architecture" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0172-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "clean architecture", "separation of concerns" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0173-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "clean architecture", "solid" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0174-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "cloudflare", "cdn" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0175-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "cloudflare", "cloud" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0176-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "cloudflare", "edge computing" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0177-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "cloudflare", "networking" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0178-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "cloudformation", "aws" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0179-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "cloudformation", "bicep" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0180-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "cloudformation", "iac" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0181-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "cloudformation", "infrastructure" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0182-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "cloudformation", "terraform" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0183-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "cloudwatch", "datadog" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0184-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "cloudwatch", "logging" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0185-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "cloudwatch", "monitoring" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0186-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "cloudwatch", "observability" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0187-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "cloudwatch", "prometheus" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0188-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "confluence", "collaboration" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0189-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "confluence", "documentation" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0190-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "confluence", "notion" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0191-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "confluence", "sharepoint" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0192-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "confluence", "wiki" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0193-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "cosmos db", "azure" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0194-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "cosmos db", "document db" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0195-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "cosmos db", "dynamodb" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0196-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "cosmos db", "mongodb" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0197-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "cosmos db", "nosql" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0198-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "cqrs", "clean architecture" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0199-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "cqrs", "command pattern" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0200-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "cqrs", "event sourcing" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0201-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "cqrs", "mediator" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0202-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "cqrs", "mediatr" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0203-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "css", "bootstrap" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0204-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "css", "frontend" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0205-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "css", "material ui" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0206-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "css", "sass" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0207-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "css", "scss" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0208-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "css", "styled components" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0209-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "css", "tailwind" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0210-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "cypress", "automation" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0211-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "cypress", "e2e" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0212-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "cypress", "playwright" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0213-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "cypress", "selenium" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0214-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "cypress", "testing" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0215-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "dapper", "ado.net" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0216-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "dapper", "ef core" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0217-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "dapper", "entity framework" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0218-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "dapper", "micro-orm" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0219-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "dapper", "orm" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0220-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "dapper", "sql" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0221-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "data lake", "adls" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0222-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "data lake", "data engineering" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0223-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "data lake", "databricks" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0224-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "data lake", "delta lake" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0225-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "data lake", "s3" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0226-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "data warehouse", "bigquery" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0227-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "data warehouse", "data engineering" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0228-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "data warehouse", "redshift" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0229-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "data warehouse", "snowflake" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0230-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "data warehouse", "sql" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0231-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "databricks", "azure" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0232-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "databricks", "data engineering" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0233-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "databricks", "delta lake" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0234-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "databricks", "etl" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0235-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "databricks", "pyspark" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0236-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "databricks", "spark" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0237-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "datadog", "grafana" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0238-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "datadog", "monitoring" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0239-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "datadog", "new relic" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0240-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "datadog", "observability" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0241-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "datadog", "prometheus" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0242-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "dbt", "data engineering" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0243-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "dbt", "data pipeline" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0244-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "dbt", "etl" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0245-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "dbt", "sql" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0246-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "dbt", "transformation" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0247-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "ddd", "aggregate" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0248-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "ddd", "bounded context" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0249-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "ddd", "clean architecture" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0250-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "ddd", "domain-driven design" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0251-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "ddd", "value object" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0252-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "delta lake", "data engineering" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0253-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "delta lake", "data lake" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0254-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "delta lake", "databricks" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0255-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "delta lake", "spark" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0256-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "devsecops", "devops" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0257-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "devsecops", "owasp" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0258-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "devsecops", "security" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0259-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "devsecops", "snyk" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0260-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "devsecops", "vulnerability scanning" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0261-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "django", "fastapi" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0262-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "django", "flask" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0263-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "django", "mvc" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0264-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "django", "orm" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0265-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "django", "python" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0266-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "docker", "compose" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0267-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "docker", "container" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0268-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "docker", "devops" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0269-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "docker", "kubernetes" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0270-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "docker", "podman" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0271-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "docker", "virtualization" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0272-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "dynamics 365", "crm" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0273-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "dynamics 365", "erp" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0274-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "dynamics 365", "microsoft" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0275-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "dynamics 365", "power platform" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0276-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "dynamics 365", "salesforce" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0277-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "dynamodb", "aws" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0278-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "dynamodb", "cosmos db" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0279-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "dynamodb", "document db" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0280-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "dynamodb", "mongodb" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0281-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "dynamodb", "nosql" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0282-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "ec2", "aws" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0283-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "ec2", "azure vm" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0284-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "ec2", "cloud compute" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0285-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "ec2", "gcp compute" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0286-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "ec2", "virtual machine" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0287-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "ec2", "vm" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0288-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "ecs", "aws" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0289-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "ecs", "container" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0290-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "ecs", "docker" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0291-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "ecs", "fargate" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0292-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "ecs", "kubernetes" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0293-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "ef core", "dapper" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0294-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "ef core", "database" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0295-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "ef core", "entity framework" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0296-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "ef core", "linq" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0297-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "ef core", "orm" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0298-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "ef core", "sql" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0299-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "ejb", "dependency injection" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0300-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "ejb", "j2ee" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0301-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "ejb", "java" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0302-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "ejb", "java ee" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0303-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "ejb", "spring" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0304-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "ejb", "spring boot" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0305-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "eks", "aks" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0306-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "eks", "aws" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0307-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "eks", "container orchestration" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0308-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "eks", "gke" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0309-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "eks", "kubernetes" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0310-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "elasticsearch", "full-text" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0311-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "elasticsearch", "kibana" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0312-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "elasticsearch", "logging" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0313-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "elasticsearch", "opensearch" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0314-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "elasticsearch", "search" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0315-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "elasticsearch", "solr" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0316-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "elixir", "backend" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0317-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "elixir", "concurrent" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0318-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "elixir", "erlang" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0319-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "elixir", "functional" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0320-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "elixir", "phoenix" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0321-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "entity framework", "ado.net" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0322-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "entity framework", "dapper" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0323-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "entity framework", "ef core" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0324-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "entity framework", "linq" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0325-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "entity framework", "orm" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0326-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "entity framework", "sql" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0327-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "etl", "airflow" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0328-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "etl", "data pipeline" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0329-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "etl", "dbt" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0330-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "etl", "ingestion" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0331-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "etl", "integration" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0332-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "etl", "ssis" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0333-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "etl", "transformation" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0334-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "event sourcing", "cqrs" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0335-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "event sourcing", "domain events" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0336-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "event sourcing", "event-driven" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0337-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "event sourcing", "mediatr" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0338-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "event sourcing", "outbox pattern" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0339-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "express", "backend" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0340-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "express", "fastapi" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0341-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "express", "flask" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0342-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "express", "node.js" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0343-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "express", "rest api" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0344-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "fastapi", "async" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0345-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "fastapi", "django" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0346-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "fastapi", "flask" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0347-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "fastapi", "python" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0348-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "fastapi", "rest api" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0349-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "financial reporting", "accounting" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0350-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "financial reporting", "gaap" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0351-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "financial reporting", "ifrs" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0352-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "financial reporting", "power bi" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0353-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "financial reporting", "reconciliation" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0354-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "firebase", "auth" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0355-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "firebase", "aws" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0356-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "firebase", "azure" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0357-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "firebase", "nosql" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0358-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "firebase", "real-time database" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0359-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "flask", "django" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0360-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "flask", "fastapi" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0361-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "flask", "python" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0362-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "flask", "rest api" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0363-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "flask", "web framework" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0364-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "flutter", "cross-platform" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0365-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "flutter", "dart" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0366-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "flutter", "mobile" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0367-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "flutter", "react native" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0368-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "gcp", "aws" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0369-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "gcp", "azure" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0370-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "gcp", "bigquery" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0371-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "gcp", "cloud" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0372-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "gcp", "firebase" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0373-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "gcp", "gke" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0374-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "gcp", "kubernetes" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0375-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "git", "bitbucket" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0376-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "git", "github" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0377-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "git", "gitlab" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0378-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "git", "source control" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0379-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "git", "version control" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0380-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "github actions", "azure devops" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0381-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "github actions", "ci/cd" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0382-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "github actions", "devops" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0383-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "github actions", "gitlab ci" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0384-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "github actions", "jenkins" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0385-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "gitlab ci", "ci/cd" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0386-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "gitlab ci", "devops" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0387-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "gitlab ci", "github actions" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0388-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "gitlab ci", "jenkins" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0389-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "gitlab ci", "pipeline" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0390-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "go", ".net" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0391-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "go", "api" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0392-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "go", "c#" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0393-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "go", "concurrent" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0394-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "go", "microservices" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0395-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "go", "rust" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0396-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "gradle", "build tool" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0397-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "gradle", "dependency management" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0398-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "gradle", "maven" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0399-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "grafana", "datadog" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0400-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "grafana", "kibana" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0401-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "grafana", "monitoring" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0402-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "grafana", "observability" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0403-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "grafana", "prometheus" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0404-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "graphql", "api" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0405-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "graphql", "hasura" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0406-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "graphql", "odata" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0407-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "graphql", "query language" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0408-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "graphql", "rest api" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0409-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "grpc", "microservices" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0410-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "grpc", "protobuf" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0411-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "grpc", "rest api" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0412-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "grpc", "rpc" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0413-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "grpc", "thrift" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0414-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "hangfire", "background jobs" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0415-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "hangfire", "quartz" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0416-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "hangfire", "scheduler" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0417-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "hangfire", "worker service" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0418-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "helm", "container" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0419-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "helm", "devops" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0420-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "helm", "k8s" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0421-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "helm", "kubernetes" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0422-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "helm", "kustomize" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0423-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "hibernate", "database" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0424-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "hibernate", "entity framework" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0425-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "hibernate", "jpa" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0426-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "hibernate", "orm" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0427-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "hibernate", "sql" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0428-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "htmx", "ajax" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0429-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "htmx", "frontend" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0430-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "htmx", "javascript" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0431-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "htmx", "jquery" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0432-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "hugging face", "llm" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0433-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "hugging face", "ml" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0434-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "hugging face", "nlp" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0435-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "hugging face", "pytorch" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0436-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "hugging face", "transformers" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0437-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "ibm mq", "activemq" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0438-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "ibm mq", "jms" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0439-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "ibm mq", "kafka" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0440-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "ibm mq", "messaging" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0441-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "ibm mq", "mq" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0442-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "ibm mq", "rabbitmq" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0443-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "identity server", "auth0" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0444-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "identity server", "keycloak" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0445-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "identity server", "oauth2" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0446-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "identity server", "openid connect" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0447-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "identity server", "sso" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0448-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "j2ee", "cdi" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0449-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "j2ee", "ejb" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0450-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "j2ee", "hibernate" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0451-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "j2ee", "jakarta ee" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0452-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "j2ee", "java" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0453-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "j2ee", "java ee" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0454-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "j2ee", "java enterprise" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0455-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "j2ee", "jax-rs" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0456-4000-a000-000000000000"),
                column: "JobSkill",
                value: "j2ee");

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0457-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "j2ee", "jpa" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0458-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "j2ee", "jsp" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0459-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "j2ee", "servlet" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0460-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "j2ee", "spring" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0461-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "j2ee", "spring boot" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0462-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "jakarta ee", "hibernate" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0463-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "jakarta ee", "j2ee" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0464-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "jakarta ee", "java" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0465-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "jakarta ee", "java ee" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0466-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "jakarta ee", "jpa" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0467-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "jakarta ee", "microprofile" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0468-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "jakarta ee", "spring" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0469-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "jakarta ee", "spring boot" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0470-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "java", ".net" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0471-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "java", "c#" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0472-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "java", "jvm" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0473-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "java", "kotlin" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0474-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "java", "scala" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0475-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "java", "spring" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0476-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "java ee", "ejb" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0477-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "java ee", "hibernate" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0478-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "java ee", "j2ee" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0479-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "java ee", "jakarta ee" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0480-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "java ee", "java" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0481-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "java ee", "jms" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0482-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "java ee", "jpa" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0483-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "java ee", "servlet" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0484-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "java ee", "spring" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0485-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "java ee", "spring boot" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0486-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "jax-rs", "j2ee" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0487-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "jax-rs", "java" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0488-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "jax-rs", "jersey" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0489-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "jax-rs", "rest api" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0490-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "jax-rs", "restful" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0491-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "jax-rs", "spring mvc" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0492-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "jboss", "application server" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0493-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "jboss", "j2ee" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0494-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "jboss", "java" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0495-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "jboss", "spring boot" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0496-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "jboss", "wildfly" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0497-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "jdbc", "connection pool" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0498-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "jdbc", "database" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0499-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "jdbc", "datasource" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0500-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "jdbc", "hibernate" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0501-4000-a000-000000000000"),
                column: "JobSkill",
                value: "jdbc");

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0502-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "jdbc", "sql" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0503-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "jenkins", "azure devops" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0504-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "jenkins", "ci/cd" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0505-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "jenkins", "devops" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0506-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "jenkins", "github actions" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0507-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "jenkins", "pipeline" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0508-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "jenkins", "teamcity" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0509-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "jest", "jasmine" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0510-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "jest", "javascript testing" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0511-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "jest", "mocha" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0512-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "jest", "vitest" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0513-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "jest", "xunit" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0514-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "jira", "agile" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0515-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "jira", "azure devops" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0516-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "jira", "linear" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0517-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "jira", "project management" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0518-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "jira", "trello" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0519-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "jms", "activemq" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0520-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "jms", "ibm mq" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0521-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "jms", "java messaging" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0522-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "jms", "kafka" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0523-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "jms", "messaging" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0524-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "jms", "rabbitmq" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0525-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "jpa", "database" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0526-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "jpa", "entity framework" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0527-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "jpa", "hibernate" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0528-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "jpa", "orm" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0529-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "jquery", "ajax" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0530-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "jquery", "frontend" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0531-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "jquery", "javascript" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0532-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "jquery", "typescript" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0533-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "jsp", "j2ee" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0534-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "jsp", "java" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0535-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "jsp", "spring mvc" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0536-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "jsp", "template engine" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0537-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "jsp", "thymeleaf" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0538-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "jupyter", "analytics" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0539-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "jupyter", "data engineering" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0540-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "jupyter", "data science" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0541-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "jupyter", "notebook" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0542-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "jupyter", "python" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0543-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "jwt", "authentication" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0544-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "jwt", "bearer token" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0545-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "jwt", "identity" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0546-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "jwt", "oauth2" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0547-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "jwt", "openid" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0548-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "jwt", "session" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0549-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "kafka", "azure service bus" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0550-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "kafka", "event hub" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0551-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "kafka", "event-driven" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0552-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "kafka", "messaging" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0553-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "kafka", "nats" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0554-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "kafka", "pub-sub" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0555-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "kafka", "rabbitmq" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0556-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "kanban", "agile" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0557-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "kanban", "jira" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0558-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "kanban", "lean" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0559-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "kanban", "scrum" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0560-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "kanban", "workflow" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0561-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "keras", "deep learning" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0562-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "keras", "ml" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0563-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "keras", "python" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0564-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "keras", "pytorch" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0565-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "keras", "tensorflow" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0566-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "keycloak", "auth0" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0567-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "keycloak", "identity server" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0568-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "keycloak", "ldap" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0569-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "keycloak", "oauth2" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0570-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "keycloak", "openid connect" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0571-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "keycloak", "sso" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0572-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "kotlin", "android" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0573-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "kotlin", "c#" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0574-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "kotlin", "java" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0575-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "kotlin", "jvm" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0576-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "kotlin", "spring" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0577-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "kotlin android", "android" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0578-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "kotlin android", "java android" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0579-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "kotlin android", "mobile" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0580-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "kotlin android", "swift" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0581-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "kubernetes", "container" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0582-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "kubernetes", "devops" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0583-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "kubernetes", "docker" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0584-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "kubernetes", "helm" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0585-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "kubernetes", "k8s" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0586-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "kubernetes", "openshift" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0587-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "kubernetes", "orchestration" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0588-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "langchain", "llamaindex" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0589-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "langchain", "llm" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0590-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "langchain", "openai" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0591-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "langchain", "semantic kernel" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0592-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "ldap", "active directory" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0593-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "ldap", "enterprise auth" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0594-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "ldap", "identity" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0595-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "ldap", "saml" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0596-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "ldap", "sso" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0597-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "llamaindex", "langchain" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0598-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "llamaindex", "llm" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0599-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "llamaindex", "rag" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0600-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "llamaindex", "semantic kernel" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0601-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "llm", "ai" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0602-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "llm", "claude" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0603-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "llm", "generative ai" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0604-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "llm", "gpt" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0605-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "llm", "language model" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0606-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "llm", "openai" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0607-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "llm", "semantic kernel" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0608-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "looker", "dashboard" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0609-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "looker", "data visualization" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0610-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "looker", "power bi" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0611-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "looker", "tableau" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0612-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "machine learning", "ai" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0613-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "machine learning", "data science" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0614-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "machine learning", "ml" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0615-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "machine learning", "pytorch" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0616-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "machine learning", "sklearn" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0617-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "machine learning", "tensorflow" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0618-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "mariadb", "database" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0619-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "mariadb", "mysql" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0620-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "mariadb", "postgresql" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0621-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "mariadb", "rdbms" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0622-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "material ui", "angular material" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0623-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "material ui", "bootstrap" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0624-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "material ui", "css" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0625-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "material ui", "frontend" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0626-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "material ui", "react" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0627-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "material ui", "tailwind css" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0628-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "maui", ".net" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0629-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "maui", "c#" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0630-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "maui", "cross-platform" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0631-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "maui", "mobile" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0632-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "maui", "xamarin" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0633-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "maven", "build tool" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0634-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "maven", "dependency management" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0635-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "maven", "gradle" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0636-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "maven", "nuget" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0637-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "mediatr", "clean architecture" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0638-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "mediatr", "command pattern" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0639-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "mediatr", "cqrs" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0640-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "mediatr", "mediator" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0641-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "memcached", "cache" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0642-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "memcached", "caching" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0643-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "memcached", "in-memory" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0644-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "memcached", "redis" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0645-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "micronaut", "java" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0646-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "micronaut", "microservices" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0647-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "micronaut", "quarkus" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0648-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "micronaut", "spring boot" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0649-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "microservices", "api gateway" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0650-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "microservices", "clean architecture" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0651-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "microservices", "distributed systems" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0652-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "microservices", "service mesh" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0653-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "microservices", "soa" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0654-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "minimal api", "asp.net core" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0655-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "minimal api", "c#" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0656-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "minimal api", "rest api" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0657-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "minimal api", "web api" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0658-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "mongodb", "cosmos db" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0659-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "mongodb", "database" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0660-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "mongodb", "document db" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0661-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "mongodb", "dynamodb" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0662-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "mongodb", "json" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0663-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "mongodb", "nosql" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0664-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "moq", "fakeiteasy" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0665-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "moq", "mocking" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0666-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "moq", "nsubstitute" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0667-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "moq", "unit testing" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0668-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "mstest", "nunit" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0669-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "mstest", "tdd" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0670-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "mstest", "unit testing" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0671-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "mstest", "xunit" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0672-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "mysql", "database" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0673-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "mysql", "mariadb" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0674-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "mysql", "mssql" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0675-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "mysql", "postgresql" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0676-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "mysql", "rdbms" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0677-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "mysql", "sql server" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0678-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "nats", "event-driven" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0679-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "nats", "kafka" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0680-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "nats", "messaging" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0681-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "nats", "pub-sub" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0682-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "nats", "rabbitmq" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0683-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "neo4j", "arangodb" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0684-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "neo4j", "database" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0685-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "neo4j", "graph database" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0686-4000-a000-000000000000"),
                column: "JobSkill",
                value: "neo4j");

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0687-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "nestjs", "asp.net core" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0688-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "nestjs", "backend" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0689-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "nestjs", "microservices" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0690-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "nestjs", "node.js" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0691-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "nestjs", "typescript" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0692-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "next.js", "angular" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0693-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "next.js", "javascript" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0694-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "next.js", "node" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0695-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "next.js", "nuxt" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0696-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "next.js", "react" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0697-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "next.js", "ssr" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0698-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "nginx", "api gateway" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0699-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "nginx", "iis" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0700-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "nginx", "load balancer" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0701-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "nginx", "reverse proxy" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0702-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "nginx", "traefik" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0703-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "node.js", ".net core" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0704-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "node.js", "backend" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0705-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "node.js", "c#" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0706-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "node.js", "express" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0707-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "node.js", "javascript" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0708-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "node.js", "typescript" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0709-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "numpy", "data analysis" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0710-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "numpy", "machine learning" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0711-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "numpy", "pandas" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0712-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "numpy", "python" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0713-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "numpy", "scientific computing" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0714-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "nunit", "mstest" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0715-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "nunit", "tdd" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0716-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "nunit", "unit testing" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0717-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "nunit", "xunit" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0718-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "nuxt", "javascript" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0719-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "nuxt", "next.js" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0720-4000-a000-000000000000"),
                column: "JobSkill",
                value: "nuxt");

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0721-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "nuxt", "vue" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0722-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "oauth2", "authentication" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0723-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "oauth2", "identity server" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0724-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "oauth2", "jwt" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0725-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "oauth2", "keycloak" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0726-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "oauth2", "openid connect" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0727-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "oauth2", "saml" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0728-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "oauth2", "sso" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0729-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "openai", "ai service" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0730-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "openai", "azure openai" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0731-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "openai", "claude" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0732-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "openai", "gpt" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0733-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "openai", "llm" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0734-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "openai", "semantic kernel" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0735-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "openid connect", "authentication" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0736-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "openid connect", "identity" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0737-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "openid connect", "jwt" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0738-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "openid connect", "keycloak" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0739-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "openid connect", "oauth2" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0740-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "openid connect", "sso" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0741-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "opensearch", "elasticsearch" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0742-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "opensearch", "full-text" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0743-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "opensearch", "logging" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0744-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "opensearch", "search" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0745-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "oracle", "database" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0746-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "oracle", "oracle ebs" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0747-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "oracle", "pl/sql" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0748-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "oracle", "postgresql" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0749-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "oracle", "rdbms" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0750-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "oracle", "sql server" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0751-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "oracle ebs", "erp" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0752-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "oracle ebs", "financial modules" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0753-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "oracle ebs", "oracle" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0754-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "oracle ebs", "r12" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0755-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "oracle ebs", "sap" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0756-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "outbox pattern", "cqrs" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0757-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "outbox pattern", "event sourcing" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0758-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "outbox pattern", "eventual consistency" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0759-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "outbox pattern", "saga" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0760-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "owasp", "appsec" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0761-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "owasp", "devsecops" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0762-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "owasp", "penetration testing" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0763-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "owasp", "security" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0764-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "owasp", "vulnerability" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0765-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "pandas", "data analysis" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0766-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "pandas", "data engineering" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0767-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "pandas", "dataframe" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0768-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "pandas", "etl" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0769-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "pandas", "numpy" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0770-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "pandas", "python" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0771-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "php", "backend" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0772-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "php", "javascript" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0773-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "php", "laravel" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0774-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "php", "python" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0775-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "php", "symfony" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0776-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "pinecone", "embeddings" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0777-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "pinecone", "rag" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0778-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "pinecone", "similarity search" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0779-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "pinecone", "vector database" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0780-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "pinecone", "weaviate" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0781-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "playwright", "automation" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0782-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "playwright", "cypress" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0783-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "playwright", "e2e" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0784-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "playwright", "selenium" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0785-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "playwright", "testing" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0786-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "postgresql", "database" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0787-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "postgresql", "mssql" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0788-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "postgresql", "mysql" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0789-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "postgresql", "oracle" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0790-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "postgresql", "rdbms" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0791-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "postgresql", "sql" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0792-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "postgresql", "sql server" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0793-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "postgresql", "tsql" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0794-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "postman", "api testing" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0795-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "postman", "insomnia" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0796-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "postman", "rest client" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0797-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "postman", "swagger" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0798-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "power bi", "dashboard" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0799-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "power bi", "data visualization" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0800-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "power bi", "looker" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0801-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "power bi", "qlik" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0802-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "power bi", "reporting" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0803-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "power bi", "ssrs" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0804-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "power bi", "tableau" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0805-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "power platform", "dynamics 365" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0806-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "power platform", "microsoft" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0807-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "power platform", "power apps" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0808-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "power platform", "power automate" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0809-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "prefect", "airflow" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0810-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "prefect", "data pipeline" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0811-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "prefect", "orchestration" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0812-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "prefect", "workflow" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0813-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "prisma", "database" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0814-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "prisma", "entity framework" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0815-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "prisma", "node.js" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0816-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "prisma", "orm" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0817-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "prisma", "typescript" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0818-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "prometheus", "datadog" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0819-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "prometheus", "grafana" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0820-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "prometheus", "metrics" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0821-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "prometheus", "monitoring" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0822-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "prometheus", "observability" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0823-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "pulumi", "devops" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0824-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "pulumi", "iac" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0825-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "pulumi", "infrastructure" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0826-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "pulumi", "terraform" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0827-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "pydantic", "data validation" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0828-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "pydantic", "dto" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0829-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "pydantic", "schema" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0830-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "pydantic", "serialization" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0831-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "pyspark", "apache spark" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0832-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "pyspark", "data engineering" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0833-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "pyspark", "databricks" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0834-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "pyspark", "etl" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0835-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "pyspark", "python" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0836-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "pytest", "bdd" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0837-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "pytest", "python testing" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0838-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "pytest", "tdd" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0839-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "pytest", "unittest" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0840-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "python", ".net" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0841-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "python", "automation" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0842-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "python", "c#" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0843-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "python", "java" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0844-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "python", "linq" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0845-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "python", "powershell" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0846-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "python", "ruby" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0847-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "python", "scripting" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0848-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "pytorch", "ai" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0849-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "pytorch", "deep learning" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0850-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "pytorch", "keras" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0851-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "pytorch", "ml" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0852-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "pytorch", "tensorflow" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0853-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "quarkus", "j2ee" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0854-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "quarkus", "java" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0855-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "quarkus", "micronaut" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0856-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "quarkus", "microservices" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0857-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "quarkus", "spring boot" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0858-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "rabbitmq", "activemq" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0859-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "rabbitmq", "azure service bus" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0860-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "rabbitmq", "kafka" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0861-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "rabbitmq", "messaging" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0862-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "rabbitmq", "mq" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0863-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "rabbitmq", "pub-sub" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0864-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "rag", "embeddings" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0865-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "rag", "langchain" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0866-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "rag", "llm" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0867-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "rag", "semantic kernel" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0868-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "rag", "vector search" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0869-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "rds", "aws" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0870-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "rds", "managed database" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0871-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "rds", "mysql" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0872-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "rds", "postgresql" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0873-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "rds", "sql server" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0874-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "react", "angular" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0875-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "react", "component" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0876-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "react", "frontend" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0877-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "react", "javascript" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0878-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "react", "next.js" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0879-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "react", "spa" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0880-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "react", "svelte" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0881-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "react", "typescript" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0882-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "react", "vue" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0883-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "react native", "cross-platform" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0884-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "react native", "flutter" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0885-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "react native", "ionic" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0886-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "react native", "mobile" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0887-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "react native", "xamarin" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0888-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "reconciliation", "accounting" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0889-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "reconciliation", "audit" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0890-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "reconciliation", "financial reporting" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0891-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "reconciliation", "gaap" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0892-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "redis", "cache" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0893-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "redis", "caching" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0894-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "redis", "distributed cache" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0895-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "redis", "in-memory" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0896-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "redis", "memcached" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0897-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "redis", "nosql" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0898-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "redshift", "aws" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0899-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "redshift", "bigquery" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0900-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "redshift", "data warehouse" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0901-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "redshift", "snowflake" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0902-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "redshift", "sql" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0903-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "rest api", "graphql" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0904-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "rest api", "grpc" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0905-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "rest api", "odata" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0906-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "rest api", "restful" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0907-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "rest api", "web api" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0908-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "ruby", "c#" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0909-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "ruby", "python" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0910-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "ruby", "rails" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0911-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "ruby", "scripting" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0912-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "ruby", "sinatra" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0913-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "rust", "c#" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0914-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "rust", "concurrent" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0915-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "rust", "go" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0916-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "rust", "performance" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0917-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "rust", "systems programming" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0918-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "s3", "aws" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0919-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "s3", "azure blob" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0920-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "s3", "blob storage" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0921-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "s3", "cloud storage" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0922-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "s3", "gcs" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0923-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "s3", "object storage" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0924-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "saga pattern", "distributed transactions" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0925-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "saga pattern", "event-driven" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0926-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "saga pattern", "microservices" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0927-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "saga pattern", "outbox" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0928-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "salesforce", "crm" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0929-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "salesforce", "dynamics 365" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0930-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "salesforce", "enterprise" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0931-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "salesforce", "salesforce apex" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0932-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "saml", "enterprise auth" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0933-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "saml", "identity" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0934-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "saml", "ldap" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0935-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "saml", "oauth2" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0936-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "saml", "sso" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0937-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "sap", "business process" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0938-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "sap", "enterprise" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0939-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "sap", "erp" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0940-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "sap", "oracle ebs" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0941-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "sass", "css" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0942-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "sass", "frontend" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0943-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "sass", "scss" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0944-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "sass", "styling" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0945-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "sass", "tailwind" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0946-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "scala", "akka" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0947-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "scala", "c#" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0948-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "scala", "functional" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0949-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "scala", "java" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0950-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "scala", "jvm" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0951-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "scikit-learn", "data science" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0952-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "scikit-learn", "machine learning" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0953-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "scikit-learn", "ml" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0954-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "scikit-learn", "python" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0955-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "scikit-learn", "pytorch" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0956-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "scikit-learn", "tensorflow" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0957-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "scrum", "agile" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0958-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "scrum", "jira" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0959-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "scrum", "kanban" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0960-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "scrum", "project management" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0961-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "scrum", "safe" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0962-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "scrum", "sprint" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0963-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "scss", "css" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0964-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "scss", "frontend" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0965-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "scss", "sass" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0966-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "scss", "styling" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0967-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "selenium", "automation" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0968-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "selenium", "cypress" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0969-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "selenium", "e2e" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0970-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "selenium", "playwright" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0971-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "selenium", "ui test" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0972-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "semantic kernel", "ai service" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0973-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "semantic kernel", "langchain" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0974-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "semantic kernel", "llamaindex" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0975-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "semantic kernel", "llm" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0976-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "semantic kernel", "openai" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0977-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "service mesh", "istio" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0978-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "service mesh", "kubernetes" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0979-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "service mesh", "linkerd" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0980-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "service mesh", "microservices" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0981-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "servlet", "http" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0982-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "servlet", "j2ee" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0983-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "servlet", "java" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0984-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "servlet", "spring mvc" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0985-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "servlet", "tomcat" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0986-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "servlet", "web" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0987-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "sharepoint", "cms" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0988-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "sharepoint", "collaboration" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0989-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "sharepoint", "document management" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0990-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "sharepoint", "microsoft" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0991-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "signalr", "push notification" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0992-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "signalr", "real-time" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0993-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "signalr", "socket.io" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0994-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "signalr", "websocket" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0995-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "snowflake", "bigquery" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0996-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "snowflake", "data warehouse" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0997-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "snowflake", "redshift" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0998-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "snowflake", "sql" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-0999-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "sns", "aws" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1000-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "sns", "kafka" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1001-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "sns", "messaging" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1002-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "sns", "notifications" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1003-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "sns", "pub-sub" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1004-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "snyk", "devsecops" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1005-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "snyk", "owasp" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1006-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "snyk", "security" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1007-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "snyk", "vulnerability scanning" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1008-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "spring", "dependency injection" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1009-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "spring", "j2ee" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1010-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "spring", "java" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1011-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "spring", "mvc" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1012-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "spring", "spring boot" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1013-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "spring boot", "j2ee" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1014-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "spring boot", "java" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1015-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "spring boot", "java ee" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1016-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "spring boot", "microservices" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1017-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "spring boot", "rest api" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1018-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "spring boot", "spring" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1019-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "spring boot", "spring mvc" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1020-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "spring security", "authentication" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1021-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "spring security", "authorization" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1022-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "spring security", "jwt" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1023-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "spring security", "oauth2" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1024-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "spring security", "security" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1025-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "sql server", "mssql" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1026-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "sql server", "mysql" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1027-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "sql server", "oracle" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1028-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "sql server", "postgresql" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1029-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "sql server", "rdbms" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1030-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "sql server", "tsql" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1031-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "sqlalchemy", "database" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1032-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "sqlalchemy", "entity framework" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1033-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "sqlalchemy", "hibernate" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1034-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "sqlalchemy", "orm" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1035-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "sqlalchemy", "python" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1036-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "sqlite", "database" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1037-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "sqlite", "embedded db" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1038-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "sqlite", "mysql" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1039-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "sqlite", "postgresql" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1040-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "sqs", "aws" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1041-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "sqs", "kafka" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1042-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "sqs", "messaging" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1043-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "sqs", "queue" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1044-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "sqs", "rabbitmq" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1045-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "ssis", "data pipeline" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1046-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "ssis", "etl" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1047-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "ssis", "integration" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1048-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "ssis", "sql server" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1049-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "ssl/tls", "certificate" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1050-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "ssl/tls", "encryption" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1051-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "ssl/tls", "https" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1052-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "ssl/tls", "security" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1053-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "ssl/tls", "tls" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1054-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "sso", "identity" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1055-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "sso", "keycloak" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1056-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "sso", "ldap" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1057-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "sso", "oauth2" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1058-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "sso", "openid connect" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1059-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "sso", "saml" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1060-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "ssrs", "crystal reports" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1061-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "ssrs", "data visualization" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1062-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "ssrs", "power bi" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1063-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "ssrs", "reporting" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1064-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "storybook", "angular" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1065-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "storybook", "component library" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1066-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "storybook", "design system" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1067-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "storybook", "frontend" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1068-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "storybook", "react" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1069-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "streamlit", "analytics" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1070-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "streamlit", "dashboard" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1071-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "streamlit", "data visualization" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1072-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "streamlit", "python" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1073-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "streamlit", "web app" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1074-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "svelte", "angular" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1075-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "svelte", "frontend" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1076-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "svelte", "javascript" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1077-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "svelte", "react" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1078-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "svelte", "vue" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1079-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "swift", "ios" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1080-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "swift", "kotlin" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1081-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "swift", "mobile" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1082-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "swift", "objective-c" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1083-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "tableau", "dashboard" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1084-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "tableau", "data visualization" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1085-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "tableau", "looker" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1086-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "tableau", "power bi" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1087-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "tableau", "reporting" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1088-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "tailwind css", "bootstrap" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1089-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "tailwind css", "css" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1090-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "tailwind css", "frontend" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1091-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "tailwind css", "material ui" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1092-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "tailwind css", "react" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1093-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "tailwind css", "styling" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1094-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "tensorflow", "ai" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1095-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "tensorflow", "deep learning" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1096-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "tensorflow", "keras" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1097-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "tensorflow", "ml" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1098-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "tensorflow", "pytorch" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1099-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "terraform", "ansible" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1100-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "terraform", "bicep" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1101-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "terraform", "cloud" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1102-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "terraform", "devops" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1103-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "terraform", "iac" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1104-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "terraform", "infrastructure" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1105-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "terraform", "pulumi" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1106-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "testcontainers", "database testing" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1107-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "testcontainers", "docker" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1108-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "testcontainers", "integration testing" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1109-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "tomcat", "embedded server" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1110-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "tomcat", "java" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1111-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "tomcat", "servlet" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1112-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "tomcat", "spring boot" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1113-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "tomcat", "web server" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1114-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "vault", "encryption" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1115-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "vault", "hashicorp" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1116-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "vault", "secrets management" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1117-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "vault", "security" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1118-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "vector database", "embeddings" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1119-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "vector database", "pinecone" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1120-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "vector database", "rag" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1121-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "vector database", "similarity search" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1122-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "vector database", "weaviate" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1123-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "vite", "bundler" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1124-4000-a000-000000000000"),
                column: "JobSkill",
                value: "vite");

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1125-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "vite", "javascript" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1126-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "vite", "rollup" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1127-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "vite", "webpack" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1128-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "vue", "angular" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1129-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "vue", "component" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1130-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "vue", "javascript" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1131-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "vue", "nuxt" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1132-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "vue", "react" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1133-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "vue", "spa" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1134-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "vue", "typescript" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1135-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "web api", ".net core" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1136-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "web api", "api" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1137-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "web api", "c#" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1138-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "web api", "endpoint" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1139-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "web api", "minimal api" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1140-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "web api", "rest api" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1141-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "weblogic", "application server" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1142-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "weblogic", "j2ee" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1143-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "weblogic", "java" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1144-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "weblogic", "jboss" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1145-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "weblogic", "spring boot" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1146-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "webpack", "bundler" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1147-4000-a000-000000000000"),
                column: "JobSkill",
                value: "webpack");

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1148-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "webpack", "javascript" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1149-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "webpack", "rollup" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1150-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "webpack", "vite" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1151-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "wildfly", "application server" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1152-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "wildfly", "j2ee" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1153-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "wildfly", "java" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1154-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "wildfly", "jboss" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1155-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "wildfly", "spring boot" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1156-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "xamarin", ".net" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1157-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "xamarin", "c#" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1158-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "xamarin", "maui" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1159-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "xamarin", "mobile" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1160-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "xamarin", "react native" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1161-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "xunit", "bdd" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1162-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "xunit", "jest" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1163-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "xunit", "mstest" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1164-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "xunit", "nunit" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1165-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "xunit", "tdd" });

            migrationBuilder.UpdateData(
                table: "SkillEquivalences",
                keyColumn: "Id",
                keyValue: new Guid("20260419-1166-4000-a000-000000000000"),
                columns: new[] { "JobSkill", "ResumeEquivalent" },
                values: new object[] { "xunit", "unit testing" });
        }
    }
}
