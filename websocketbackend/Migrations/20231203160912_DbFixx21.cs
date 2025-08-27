using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace websocketbackend.Migrations
{
    /// <inheritdoc />
    public partial class DbFixx21 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "BannerId",
                table: "Users",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Users_BannerId",
                table: "Users",
                column: "BannerId");

            migrationBuilder.AddForeignKey(
                name: "FK_Users_Users_BannerId",
                table: "Users",
                column: "BannerId",
                principalTable: "Users",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Users_Users_BannerId",
                table: "Users");

            migrationBuilder.DropIndex(
                name: "IX_Users_BannerId",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "BannerId",
                table: "Users");
        }
    }
}
