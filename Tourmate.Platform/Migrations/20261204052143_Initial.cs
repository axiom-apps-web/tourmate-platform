using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Tourmate.Platform.Migrations
{
    /// <inheritdoc />
    public partial class Initial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterDatabase()
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.Sql(
                """
                CREATE TABLE IF NOT EXISTS `active_tours` (
                    `id` int NOT NULL AUTO_INCREMENT,
                    `tour_schedule_id` int NOT NULL,
                    `guide_id` int NOT NULL,
                    `status` varchar(20) NOT NULL,
                    `current_latitude` double NOT NULL,
                    `current_longitude` double NOT NULL,
                    `started_at` datetime NOT NULL,
                    `finished_at` datetime NULL,
                    `created_at` datetime NULL,
                    `updated_at` datetime NULL,
                    PRIMARY KEY (`id`)
                ) CHARACTER SET=utf8mb4;
                """);
            migrationBuilder.Sql(
                """
                CREATE TABLE IF NOT EXISTS `incidents` (
                    `id` int NOT NULL AUTO_INCREMENT,
                    `uuid` varchar(255) NOT NULL,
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
                    PRIMARY KEY (`id`),
                    INDEX `i_x_incidents_active_tour_id` (`active_tour_id`),
                    UNIQUE INDEX `i_x_incidents_uuid` (`uuid`)
                ) CHARACTER SET=utf8mb4;
                """);
            migrationBuilder.Sql(
                """
                CREATE TABLE IF NOT EXISTS `profiles` (
                    `id` int NOT NULL AUTO_INCREMENT,
                    `user_id` int NOT NULL,
                    `first_name` longtext NOT NULL,
                    `last_name` longtext NOT NULL,
                    `email_address` longtext NOT NULL,
                    `address_street` longtext NOT NULL,
                    `address_number` longtext NOT NULL,
                    `address_city` longtext NOT NULL,
                    `address_postal_code` longtext NOT NULL,
                    `address_country` longtext NOT NULL,
                    `created_at` datetime NULL,
                    `updated_at` datetime NULL,
                    PRIMARY KEY (`id`)
                ) CHARACTER SET=utf8mb4;
                """);
            migrationBuilder.Sql(
                """
                CREATE TABLE IF NOT EXISTS `reviews` (
                    `id` int NOT NULL AUTO_INCREMENT,
                    `user_id` int NOT NULL,
                    `tour_id` int NOT NULL,
                    `rating` int NOT NULL,
                    `created_at` datetime NULL,
                    `updated_at` datetime NULL,
                    PRIMARY KEY (`id`)
                ) CHARACTER SET=utf8mb4;
                """);
            migrationBuilder.Sql(
                """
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
                    PRIMARY KEY (`id`),
                    INDEX `i_x_safety_alerts_expedition_id` (`expedition_id`),
                    INDEX `i_x_safety_alerts_status` (`status`)
                ) CHARACTER SET=utf8mb4;
                """);
            migrationBuilder.Sql(
                """
                CREATE TABLE IF NOT EXISTS `subscription_plans` (
                    `id` int NOT NULL AUTO_INCREMENT,
                    `name` varchar(120) NOT NULL,
                    `price_amount` decimal(18,2) NOT NULL,
                    `price_currency` varchar(3) NOT NULL,
                    PRIMARY KEY (`id`)
                ) CHARACTER SET=utf8mb4;
                """);
            migrationBuilder.Sql(
                """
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
                    PRIMARY KEY (`id`),
                    INDEX `i_x_telemetry_records_expedition_id` (`expedition_id`)
                ) CHARACTER SET=utf8mb4;
                """);
            migrationBuilder.Sql(
                """
                CREATE TABLE IF NOT EXISTS `tour_schedules` (
                    `id` int NOT NULL AUTO_INCREMENT,
                    `tour_id` int NOT NULL,
                    `departure_date_time` datetime NOT NULL,
                    `max_capacity` int NOT NULL,
                    `status` longtext NOT NULL,
                    PRIMARY KEY (`id`)
                ) CHARACTER SET=utf8mb4;
                """);
            migrationBuilder.Sql(
                """
                CREATE TABLE IF NOT EXISTS `tours` (
                    `id` int NOT NULL AUTO_INCREMENT,
                    `agency_id` int NOT NULL,
                    `title` longtext NOT NULL,
                    `description` longtext NOT NULL,
                    `duration` longtext NOT NULL,
                    `difficulty_level` longtext NOT NULL,
                    `amount` double NOT NULL,
                    `currency` longtext NOT NULL,
                    `status` longtext NOT NULL,
                    PRIMARY KEY (`id`)
                ) CHARACTER SET=utf8mb4;
                """);
            migrationBuilder.Sql(
                """
                CREATE TABLE IF NOT EXISTS `users` (
                    `id` int NOT NULL AUTO_INCREMENT,
                    `username` longtext NOT NULL,
                    `password_hash` longtext NOT NULL,
                    `role` int NOT NULL,
                    `created_at` datetime NULL,
                    `updated_at` datetime NULL,
                    PRIMARY KEY (`id`)
                ) CHARACTER SET=utf8mb4;
                """);
            migrationBuilder.Sql(
                """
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
                    PRIMARY KEY (`id`),
                    INDEX `i_x_wearable_records_expedition_id` (`expedition_id`)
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
                    `user_id` int NULL,
                    `distance_from_route_meters` double NULL,
                    `heart_rate` int NULL,
                    `blood_oxygen` int NULL,
                    `connectivity` varchar(32) NULL,
                    `last_sync_at` datetime NULL,
                    `created_at` datetime NULL,
                    `updated_at` datetime NULL,
                    PRIMARY KEY (`id`),
                    CONSTRAINT `f_k_location_records_incidents_incident_id`
                        FOREIGN KEY (`incident_id`) REFERENCES `incidents` (`id`) ON DELETE SET NULL,
                    INDEX `i_x_location_records_incident_id` (`incident_id`)
                ) CHARACTER SET=utf8mb4;
                """);
            migrationBuilder.Sql(
                """
                CREATE TABLE IF NOT EXISTS `comments` (
                    `id` int NOT NULL AUTO_INCREMENT,
                    `review_id` int NOT NULL,
                    `content` varchar(500) NOT NULL,
                    `created_at` datetime NULL,
                    `updated_at` datetime NULL,
                    PRIMARY KEY (`id`),
                    CONSTRAINT `f_k_comments_reviews_review_id`
                        FOREIGN KEY (`review_id`) REFERENCES `reviews` (`id`) ON DELETE CASCADE,
                    INDEX `i_x_comments_review_id` (`review_id`)
                ) CHARACTER SET=utf8mb4;
                """);
            migrationBuilder.Sql(
                """
                CREATE TABLE IF NOT EXISTS `agency_subscriptions` (
                    `id` int NOT NULL AUTO_INCREMENT,
                    `agency_id` int NOT NULL,
                    `plan_id` int NOT NULL,
                    `status` varchar(30) NOT NULL,
                    `activated_at` datetime(6) NULL,
                    PRIMARY KEY (`id`),
                    CONSTRAINT `f_k_agency_subscriptions_subscription_plans_plan_id`
                        FOREIGN KEY (`plan_id`) REFERENCES `subscription_plans` (`id`) ON DELETE RESTRICT,
                    INDEX `i_x_agency_subscriptions_plan_id` (`plan_id`)
                ) CHARACTER SET=utf8mb4;
                """);
            migrationBuilder.Sql(
                """
                CREATE TABLE IF NOT EXISTS `subscription_payments` (
                    `id` int NOT NULL AUTO_INCREMENT,
                    `agency_id` int NOT NULL,
                    `plan_id` int NOT NULL,
                    `amount` decimal(18,2) NOT NULL,
                    `currency` varchar(3) NOT NULL,
                    `status` varchar(30) NOT NULL,
                    `requested_at` datetime(6) NOT NULL,
                    PRIMARY KEY (`id`),
                    CONSTRAINT `f_k_subscription_payments_subscription_plans_plan_id`
                        FOREIGN KEY (`plan_id`) REFERENCES `subscription_plans` (`id`) ON DELETE RESTRICT,
                    INDEX `i_x_subscription_payments_plan_id` (`plan_id`)
                ) CHARACTER SET=utf8mb4;
                """);
            migrationBuilder.Sql(
                """
                CREATE TABLE IF NOT EXISTS `participants` (
                    `id` int NOT NULL AUTO_INCREMENT,
                    `tour_schedule_id` int NOT NULL,
                    `user_id` int NOT NULL,
                    `joined_at` datetime NOT NULL,
                    PRIMARY KEY (`id`),
                    CONSTRAINT `f_k_participants_tour_schedules_tour_schedule_id`
                        FOREIGN KEY (`tour_schedule_id`) REFERENCES `tour_schedules` (`id`) ON DELETE CASCADE,
                    UNIQUE INDEX `i_x_participants_tour_schedule_id_user_id` (`tour_schedule_id`, `user_id`)
                ) CHARACTER SET=utf8mb4;
                """);
            migrationBuilder.Sql(
                """
                CREATE TABLE IF NOT EXISTS `checkpoints` (
                    `id` int NOT NULL AUTO_INCREMENT,
                    `name` longtext NOT NULL,
                    `xaxis` double NOT NULL,
                    `yaxis` double NOT NULL,
                    `order` int NOT NULL,
                    `description` longtext NOT NULL,
                    `tour_id` int NOT NULL,
                    PRIMARY KEY (`id`),
                    CONSTRAINT `f_k_checkpoints_tours_tour_id`
                        FOREIGN KEY (`tour_id`) REFERENCES `tours` (`id`) ON DELETE CASCADE,
                    INDEX `i_x_checkpoints_tour_id` (`tour_id`)
                ) CHARACTER SET=utf8mb4;
                """);
            migrationBuilder.Sql(
                """
                CREATE TABLE IF NOT EXISTS `tour_guides` (
                    `id` int NOT NULL AUTO_INCREMENT,
                    `user_id` int NOT NULL,
                    `agency_id` int NOT NULL,
                    `languages` longtext NOT NULL,
                    `phone_number` varchar(32) NOT NULL,
                    PRIMARY KEY (`id`),
                    CONSTRAINT `f_k_tour_guides__user_user_id`
                        FOREIGN KEY (`user_id`) REFERENCES `users` (`id`) ON DELETE RESTRICT,
                    UNIQUE INDEX `i_x_tour_guides_user_id` (`user_id`)
                ) CHARACTER SET=utf8mb4;
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // This baseline may run against populated databases, so rollback must not drop their tables.
        }
    }
}
