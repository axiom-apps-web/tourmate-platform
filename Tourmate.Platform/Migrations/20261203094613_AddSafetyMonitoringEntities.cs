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
