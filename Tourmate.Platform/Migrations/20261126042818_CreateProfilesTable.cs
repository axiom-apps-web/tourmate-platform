using System;
using Microsoft.EntityFrameworkCore.Migrations;
using MySql.EntityFrameworkCore.Metadata;

#nullable disable

namespace Tourmate.Platform.Migrations
{
    /// <inheritdoc />
    public partial class CreateProfilesTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            if (migrationBuilder.ActiveProvider == "MySql.EntityFrameworkCore")
            {
                migrationBuilder.Sql("""
                    CREATE TABLE IF NOT EXISTS `profiles` (
                        `id` int NOT NULL AUTO_INCREMENT,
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
                        CONSTRAINT `p_k_profiles` PRIMARY KEY (`id`)
                    ) CHARACTER SET=utf8mb4;
                    """);
                return;
            }

            migrationBuilder.CreateTable(
                name: "profiles",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    first_name = table.Column<string>(type: "longtext", nullable: false),
                    last_name = table.Column<string>(type: "longtext", nullable: false),
                    email_address = table.Column<string>(type: "longtext", nullable: false),
                    address_street = table.Column<string>(type: "longtext", nullable: false),
                    address_number = table.Column<string>(type: "longtext", nullable: false),
                    address_city = table.Column<string>(type: "longtext", nullable: false),
                    address_postal_code = table.Column<string>(type: "longtext", nullable: false),
                    address_country = table.Column<string>(type: "longtext", nullable: false),
                    created_at = table.Column<DateTimeOffset>(type: "datetime", nullable: true),
                    updated_at = table.Column<DateTimeOffset>(type: "datetime", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("p_k_profiles", x => x.id);
                })
                .Annotation("MySQL:Charset", "utf8mb4");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "profiles");
        }
    }
}
