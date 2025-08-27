using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace websocketbackend.Migrations
{
    /// <inheritdoc />
    public partial class DbFix48 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "IpAddress",
                table: "ActiveUsers",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IpAddress",
                table: "ActiveUsers");
        }
    }
}
