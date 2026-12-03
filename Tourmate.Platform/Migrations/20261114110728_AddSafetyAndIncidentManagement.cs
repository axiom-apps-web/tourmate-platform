using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Tourmate.Platform.Migrations
{
    /// <inheritdoc />
    public partial class AddSafetyAndIncidentManagement : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(
                """
                CREATE TABLE IF NOT EXISTS `incidents` (
                    `id` int NOT NULL AUTO_INCREMENT,
                    `uuid` longtext NOT NULL,
                    `active_tour_id` int NOT NULL,
                    `reported_by_user_id` int NOT NULL,
                    `description` longtext NOT NULL,
                    `latitude` double NOT NULL,
                    `longitude` double NOT NULL,
                    `reported_at` datetime NOT NULL,
                    `status` longtext NOT NULL,
                    `severity` longtext NOT NULL,
                    `resolution_note` longtext NULL,
                    `reporter_role` longtext NOT NULL,
                    `created_at` datetime NULL,
                    `updated_at` datetime NULL,
                    CONSTRAINT `p_k_incidents` PRIMARY KEY (`id`)
                ) CHARACTER SET=utf8mb4;
                """);

            migrationBuilder.Sql(
                """
                CREATE TABLE IF NOT EXISTS `location_records` (
                    `id` int NOT NULL AUTO_INCREMENT,
                    `incident_id` int NULL,
                    `expedition_id` int NOT NULL,
                    `tourist_id` int NOT NULL,
                    `latitude` longtext NOT NULL,
                    `longitude` longtext NOT NULL,
                    `recorded_at` datetime NOT NULL,
                    `expected_latitude` longtext NULL,
                    `expected_longitude` longtext NULL,
                    `alerts` longtext NULL,
                    `telemetry` longtext NULL,
                    `wearables` longtext NULL,
                    `created_at` datetime NULL,
                    `updated_at` datetime NULL,
                    CONSTRAINT `p_k_location_records` PRIMARY KEY (`id`),
                    CONSTRAINT `f_k_location_records_incidents_incident_id`
                        FOREIGN KEY (`incident_id`) REFERENCES `incidents` (`id`) ON DELETE SET NULL
                ) CHARACTER SET=utf8mb4;
                """);

        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "location_records");

            migrationBuilder.DropTable(
                name: "incidents");
        }
    }
}
