using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace websocketbackend.Migrations
{
    /// <inheritdoc />
    public partial class DbFix8 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsMale",
                table: "Users",
                type: "bit",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsMale",
                table: "Users");
        }
    }
}
