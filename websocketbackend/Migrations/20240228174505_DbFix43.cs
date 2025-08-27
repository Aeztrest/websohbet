using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace websocketbackend.Migrations
{
    /// <inheritdoc />
    public partial class DbFix43 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BotRooms");

            migrationBuilder.DropColumn(
                name: "ChangeModeInterval",
                table: "Bots");

            migrationBuilder.DropColumn(
                name: "ChangeRoomInterval",
                table: "Bots");

            migrationBuilder.DropColumn(
                name: "LastChangeModeTime",
                table: "Bots");

            migrationBuilder.DropColumn(
                name: "LastChangeRoomTime",
                table: "Bots");

            migrationBuilder.DropColumn(
                name: "LastLoginOutTime",
                table: "Bots");

            migrationBuilder.DropColumn(
                name: "LoginOutInterval",
                table: "Bots");

            migrationBuilder.AddColumn<bool>(
                name: "CanSendMessage",
                table: "Bots",
                type: "bit",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CanSendMessage",
                table: "Bots");

            migrationBuilder.AddColumn<int>(
                name: "ChangeModeInterval",
                table: "Bots",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ChangeRoomInterval",
                table: "Bots",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastChangeModeTime",
                table: "Bots",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastChangeRoomTime",
                table: "Bots",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastLoginOutTime",
                table: "Bots",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "LoginOutInterval",
                table: "Bots",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "BotRooms",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BotId = table.Column<int>(type: "int", nullable: false),
                    RoomId = table.Column<int>(type: "int", nullable: false),
                    CreateTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BotRooms", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BotRooms_Bots_BotId",
                        column: x => x.BotId,
                        principalTable: "Bots",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_BotRooms_Rooms_RoomId",
                        column: x => x.RoomId,
                        principalTable: "Rooms",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_BotRooms_BotId",
                table: "BotRooms",
                column: "BotId");

            migrationBuilder.CreateIndex(
                name: "IX_BotRooms_RoomId",
                table: "BotRooms",
                column: "RoomId");
        }
    }
}
