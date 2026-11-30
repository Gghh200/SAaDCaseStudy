using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AttendanceMonitoringSystem.Web.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate345 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Salt",
                table: "Students",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Salt",
                table: "Staff",
                type: "text",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Salt",
                table: "Students");

            migrationBuilder.DropColumn(
                name: "Salt",
                table: "Staff");
        }
    }
}
