using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace websocketbackend.Migrations
{
    /// <inheritdoc />
    public partial class DbFix38 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "CanGuestsSendPrivateMessage",
                table: "Settings",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "CanMembersSendAddFriend",
                table: "Settings",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "CanMembersSendInvite",
                table: "Settings",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "CanMembersSendPrivateMessage",
                table: "Settings",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CanGuestsSendPrivateMessage",
                table: "Settings");

            migrationBuilder.DropColumn(
                name: "CanMembersSendAddFriend",
                table: "Settings");

            migrationBuilder.DropColumn(
                name: "CanMembersSendInvite",
                table: "Settings");

            migrationBuilder.DropColumn(
                name: "CanMembersSendPrivateMessage",
                table: "Settings");
        }
    }
}
