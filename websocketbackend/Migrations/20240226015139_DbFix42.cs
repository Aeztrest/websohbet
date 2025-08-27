using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace websocketbackend.Migrations
{
    /// <inheritdoc />
    public partial class DbFix42 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ModeId",
                table: "Bots",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Bots_ModeId",
                table: "Bots",
                column: "ModeId");

            migrationBuilder.AddForeignKey(
                name: "FK_Bots_Modes_ModeId",
                table: "Bots",
                column: "ModeId",
                principalTable: "Modes",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Bots_Modes_ModeId",
                table: "Bots");

            migrationBuilder.DropIndex(
                name: "IX_Bots_ModeId",
                table: "Bots");

            migrationBuilder.DropColumn(
                name: "ModeId",
                table: "Bots");
        }
    }
}
