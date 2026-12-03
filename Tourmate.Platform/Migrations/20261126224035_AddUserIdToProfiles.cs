using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Tourmate.Platform.Migrations
{
    /// <inheritdoc />
    public partial class AddUserIdToProfiles : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            if (migrationBuilder.ActiveProvider == "MySql.EntityFrameworkCore")
            {
                migrationBuilder.Sql(
                    "DROP PROCEDURE IF EXISTS `tm_add_profiles_user_id_20261126224035`;",
                    suppressTransaction: true);
                migrationBuilder.Sql("""
                    CREATE PROCEDURE `tm_add_profiles_user_id_20261126224035`()
                    BEGIN
                        DECLARE CONTINUE HANDLER FOR SQLSTATE '42S21' BEGIN END;
                        ALTER TABLE `profiles` ADD `user_id` int NOT NULL DEFAULT 0;
                    END;
                    """,
                    suppressTransaction: true);
                migrationBuilder.Sql(
                    "CALL `tm_add_profiles_user_id_20261126224035`();",
                    suppressTransaction: true);
                migrationBuilder.Sql(
                    "DROP PROCEDURE `tm_add_profiles_user_id_20261126224035`;",
                    suppressTransaction: true);
                return;
            }

            migrationBuilder.AddColumn<int>(
                name: "user_id",
                table: "profiles",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "user_id",
                table: "profiles");
        }
    }
}
