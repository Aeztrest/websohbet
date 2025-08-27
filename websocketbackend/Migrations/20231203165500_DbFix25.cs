using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace websocketbackend.Migrations
{
    /// <inheritdoc />
    public partial class DbFix25 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "CanSeeAdminLogs",
                table: "Users",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "CanSeeAdminLogs",
                table: "Ranks",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CanSeeAdminLogs",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "CanSeeAdminLogs",
                table: "Ranks");
        }
    }
}
