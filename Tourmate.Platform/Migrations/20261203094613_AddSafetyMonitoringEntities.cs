using System;
using Microsoft.EntityFrameworkCore.Migrations;
using MySql.EntityFrameworkCore.Metadata;

#nullable disable

namespace Tourmate.Platform.Migrations
{
    /// <inheritdoc />
    public partial class AddSafetyMonitoringEntities : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            if (migrationBuilder.ActiveProvider == "MySql.EntityFrameworkCore")
            {
                AddSafetyMonitoringColumns(migrationBuilder);

                migrationBuilder.Sql("""
                    CREATE TABLE IF NOT EXISTS `safety_alerts` (
                        `id` int NOT NULL AUTO_INCREMENT,
                        `expedition_id` int NULL,
                        `user_id` int NULL,
                        `incident_id` int NULL,
                        `type` varchar(32) NOT NULL,
                        `status` varchar(32) NOT NULL,
                        `message` varchar(500) NOT NULL,
                        `acknowledged_at` datetime NULL,
                        `resolved_at` datetime NULL,
                        `created_at` datetime NULL,
                        `updated_at` datetime NULL,
                        CONSTRAINT `p_k_safety_alerts` PRIMARY KEY (`id`)
                    ) CHARACTER SET=utf8mb4;
                    """);

                migrationBuilder.Sql("""
                    CREATE TABLE IF NOT EXISTS `telemetry_records` (
                        `id` int NOT NULL AUTO_INCREMENT,
                        `expedition_id` int NULL,
                        `user_id` int NULL,
                        `heart_rate` int NULL,
                        `blood_oxygen` int NULL,
                        `connectivity` longtext NULL,
                        `distance_from_route_meters` double NULL,
                        `recorded_at` datetime NOT NULL,
                        `created_at` datetime NULL,
                        `updated_at` datetime NULL,
                        CONSTRAINT `p_k_telemetry_records` PRIMARY KEY (`id`)
                    ) CHARACTER SET=utf8mb4;
                    """);

                migrationBuilder.Sql("""
                    CREATE TABLE IF NOT EXISTS `wearable_records` (
                        `id` int NOT NULL AUTO_INCREMENT,
                        `expedition_id` int NULL,
                        `user_id` int NULL,
                        `device_serial` varchar(120) NOT NULL,
                        `battery_level` int NULL,
                        `status` varchar(32) NOT NULL,
                        `last_synced_at` datetime NOT NULL,
                        `created_at` datetime NULL,
                        `updated_at` datetime NULL,
                        CONSTRAINT `p_k_wearable_records` PRIMARY KEY (`id`)
                    ) CHARACTER SET=utf8mb4;
                    """);

                CreateIndexIfNameIsUnused(
                    migrationBuilder,
                    "tm_safety_alerts_expedition_index_20261203094613",
                    "CREATE INDEX `i_x_safety_alerts_expedition_id` ON `safety_alerts` (`expedition_id`)");
                CreateIndexIfNameIsUnused(
                    migrationBuilder,
                    "tm_safety_alerts_status_index_20261203094613",
                    "CREATE INDEX `i_x_safety_alerts_status` ON `safety_alerts` (`status`)");
                CreateIndexIfNameIsUnused(
                    migrationBuilder,
                    "tm_telemetry_expedition_index_20261203094613",
                    "CREATE INDEX `i_x_telemetry_records_expedition_id` ON `telemetry_records` (`expedition_id`)");
                CreateIndexIfNameIsUnused(
                    migrationBuilder,
                    "tm_wearable_expedition_index_20261203094613",
                    "CREATE INDEX `i_x_wearable_records_expedition_id` ON `wearable_records` (`expedition_id`)");
                return;
            }

            migrationBuilder.AddColumn<int>(
                name: "blood_oxygen",
                table: "location_records",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "connectivity",
                table: "location_records",
                type: "varchar(32)",
                maxLength: 32,
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "distance_from_route_meters",
                table: "location_records",
                type: "double",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "heart_rate",
                table: "location_records",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "last_sync_at",
                table: "location_records",
                type: "datetime",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "user_id",
                table: "location_records",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "safety_alerts",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    expedition_id = table.Column<int>(type: "int", nullable: true),
                    user_id = table.Column<int>(type: "int", nullable: true),
                    incident_id = table.Column<int>(type: "int", nullable: true),
                    type = table.Column<string>(type: "varchar(32)", maxLength: 32, nullable: false),
                    status = table.Column<string>(type: "varchar(32)", maxLength: 32, nullable: false),
                    message = table.Column<string>(type: "varchar(500)", maxLength: 500, nullable: false),
                    acknowledged_at = table.Column<DateTimeOffset>(type: "datetime", nullable: true),
                    resolved_at = table.Column<DateTimeOffset>(type: "datetime", nullable: true),
                    created_at = table.Column<DateTimeOffset>(type: "datetime", nullable: true),
                    updated_at = table.Column<DateTimeOffset>(type: "datetime", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("p_k_safety_alerts", x => x.id);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "telemetry_records",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    expedition_id = table.Column<int>(type: "int", nullable: true),
                    user_id = table.Column<int>(type: "int", nullable: true),
                    heart_rate = table.Column<int>(type: "int", nullable: true),
                    blood_oxygen = table.Column<int>(type: "int", nullable: true),
                    connectivity = table.Column<string>(type: "longtext", nullable: true),
                    distance_from_route_meters = table.Column<double>(type: "double", nullable: true),
                    recorded_at = table.Column<DateTimeOffset>(type: "datetime", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "datetime", nullable: true),
                    updated_at = table.Column<DateTimeOffset>(type: "datetime", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("p_k_telemetry_records", x => x.id);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "wearable_records",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    expedition_id = table.Column<int>(type: "int", nullable: true),
                    user_id = table.Column<int>(type: "int", nullable: true),
                    device_serial = table.Column<string>(type: "varchar(120)", maxLength: 120, nullable: false),
                    battery_level = table.Column<int>(type: "int", nullable: true),
                    status = table.Column<string>(type: "varchar(32)", maxLength: 32, nullable: false),
                    last_synced_at = table.Column<DateTimeOffset>(type: "datetime", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "datetime", nullable: true),
                    updated_at = table.Column<DateTimeOffset>(type: "datetime", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("p_k_wearable_records", x => x.id);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "i_x_safety_alerts_expedition_id",
                table: "safety_alerts",
                column: "expedition_id");

            migrationBuilder.CreateIndex(
                name: "i_x_safety_alerts_status",
                table: "safety_alerts",
                column: "status");

            migrationBuilder.CreateIndex(
                name: "i_x_telemetry_records_expedition_id",
                table: "telemetry_records",
                column: "expedition_id");

            migrationBuilder.CreateIndex(
                name: "i_x_wearable_records_expedition_id",
                table: "wearable_records",
                column: "expedition_id");
        }

        private static void AddSafetyMonitoringColumns(MigrationBuilder migrationBuilder)
        {
            const string procedureName = "tm_add_safety_monitoring_columns_20261203094613";

            migrationBuilder.Sql(
                $"DROP PROCEDURE IF EXISTS `{procedureName}`;",
                suppressTransaction: true);
            migrationBuilder.Sql($$"""
                CREATE PROCEDURE `{{procedureName}}`()
                BEGIN
                    DECLARE CONTINUE HANDLER FOR 1060 BEGIN END;
                    ALTER TABLE `location_records` ADD `blood_oxygen` int NULL;
                    ALTER TABLE `location_records` ADD `connectivity` varchar(32) NULL;
                    ALTER TABLE `location_records` ADD `distance_from_route_meters` double NULL;
                    ALTER TABLE `location_records` ADD `heart_rate` int NULL;
                    ALTER TABLE `location_records` ADD `last_sync_at` datetime NULL;
                    ALTER TABLE `location_records` ADD `user_id` int NULL;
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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "safety_alerts");

            migrationBuilder.DropTable(
                name: "telemetry_records");

            migrationBuilder.DropTable(
                name: "wearable_records");

            migrationBuilder.DropColumn(
                name: "blood_oxygen",
                table: "location_records");

            migrationBuilder.DropColumn(
                name: "connectivity",
                table: "location_records");

            migrationBuilder.DropColumn(
                name: "distance_from_route_meters",
                table: "location_records");

            migrationBuilder.DropColumn(
                name: "heart_rate",
                table: "location_records");

            migrationBuilder.DropColumn(
                name: "last_sync_at",
                table: "location_records");

            migrationBuilder.DropColumn(
                name: "user_id",
                table: "location_records");
        }
    }
}
