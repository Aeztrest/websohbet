using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace websocketbackend.Migrations
{
    /// <inheritdoc />
    public partial class DbFix24 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Users_Users_BannerUserId",
                table: "Users");

            migrationBuilder.DropIndex(
                name: "IX_Users_BannerUserId",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "BannerUserId",
                table: "Users");

            migrationBuilder.AddColumn<string>(
                name: "BannerUsername",
                table: "Users",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BannerUsername",
                table: "Users");

            migrationBuilder.AddColumn<int>(
                name: "BannerUserId",
                table: "Users",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Users_BannerUserId",
                table: "Users",
                column: "BannerUserId");

            migrationBuilder.AddForeignKey(
                name: "FK_Users_Users_BannerUserId",
                table: "Users",
                column: "BannerUserId",
                principalTable: "Users",
                principalColumn: "Id");
        }
    }
}
