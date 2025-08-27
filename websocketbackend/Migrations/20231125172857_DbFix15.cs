using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace websocketbackend.Migrations
{
    /// <inheritdoc />
    public partial class DbFix15 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "RoomId",
                table: "Settings",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Settings_RoomId",
                table: "Settings",
                column: "RoomId");

            migrationBuilder.AddForeignKey(
                name: "FK_Settings_Rooms_RoomId",
                table: "Settings",
                column: "RoomId",
                principalTable: "Rooms",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Settings_Rooms_RoomId",
                table: "Settings");

            migrationBuilder.DropIndex(
                name: "IX_Settings_RoomId",
                table: "Settings");

            migrationBuilder.DropColumn(
                name: "RoomId",
                table: "Settings");
        }
    }
}
