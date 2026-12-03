using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Tourmate.Platform.Migrations
{
    /// <inheritdoc />
    public partial class AddSafetyIncidentIndexes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "uuid",
                table: "incidents",
                type: "varchar(255)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "longtext");

            if (migrationBuilder.ActiveProvider == "MySql.EntityFrameworkCore")
            {
                CreateIndexIfNameIsUnused(
                    migrationBuilder,
                    "tm_create_incident_tour_index",
                    "CREATE INDEX `i_x_incidents_active_tour_id` ON `incidents` (`active_tour_id`)");
                CreateIndexIfNameIsUnused(
                    migrationBuilder,
                    "tm_create_incident_uuid_index",
                    "CREATE UNIQUE INDEX `i_x_incidents_uuid` ON `incidents` (`uuid`)");
                return;
            }

            migrationBuilder.CreateIndex(
                name: "i_x_incidents_active_tour_id",
                table: "incidents",
                column: "active_tour_id");

            migrationBuilder.CreateIndex(
                name: "i_x_incidents_uuid",
                table: "incidents",
                column: "uuid",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "i_x_incidents_active_tour_id",
                table: "incidents");

            migrationBuilder.DropIndex(
                name: "i_x_incidents_uuid",
                table: "incidents");

            migrationBuilder.AlterColumn<string>(
                name: "uuid",
                table: "incidents",
                type: "longtext",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "varchar(255)");
        }

        private static void CreateIndexIfNameIsUnused(
            MigrationBuilder migrationBuilder,
            string procedureName,
            string createIndexSql)
        {
            migrationBuilder.Sql(
                $"DROP PROCEDURE IF EXISTS `{procedureName}`;",
                suppressTransaction: true);
            migrationBuilder.Sql($$"""
                CREATE PROCEDURE `{{procedureName}}`()
                BEGIN
                    DECLARE CONTINUE HANDLER FOR 1061 BEGIN END;
                    {{createIndexSql}};
                END;
                """,
                suppressTransaction: true);
            migrationBuilder.Sql(
                $"CALL `{procedureName}`();",
                suppressTransaction: true);
            migrationBuilder.Sql(
                $"DROP PROCEDURE `{procedureName}`;",
                suppressTransaction: true);
        }
    }
}
