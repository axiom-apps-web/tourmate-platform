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
    }
}
