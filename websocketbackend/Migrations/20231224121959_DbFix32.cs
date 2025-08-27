using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace websocketbackend.Migrations
{
    /// <inheritdoc />
    public partial class DbFix32 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsFile",
                table: "RoomMessages");

            migrationBuilder.AddColumn<string>(
                name: "Type",
                table: "RoomMessages",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "ListenVoiceChat",
                table: "ActiveUsers",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Type",
                table: "RoomMessages");

            migrationBuilder.DropColumn(
                name: "ListenVoiceChat",
                table: "ActiveUsers");

            migrationBuilder.AddColumn<bool>(
                name: "IsFile",
                table: "RoomMessages",
                type: "bit",
                nullable: true);
        }
    }
}
