using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace websocketbackend.Migrations
{
    /// <inheritdoc />
    public partial class DbFix18 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "CanBanUser",
                table: "Users",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "CanChangeUserLevel",
                table: "Users",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "CanChangeUserRank",
                table: "Users",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "CanClearChat",
                table: "Users",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "CanCreateRank",
                table: "Users",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "CanCreateRoom",
                table: "Users",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "CanDeleteRank",
                table: "Users",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "CanDeleteRoom",
                table: "Users",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "CanDeleteUser",
                table: "Users",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "CanEditBadWords",
                table: "Users",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "CanInvisible",
                table: "Users",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "CanKickFromRoom",
                table: "Users",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "CanKickFromSystem",
                table: "Users",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "CanMoveUser",
                table: "Users",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "CanResetSystem",
                table: "Users",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "CanSeeAdminPanel",
                table: "Users",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "CanSeeBotPanel",
                table: "Users",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "CanSeeLoginLogs",
                table: "Users",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "CanSeeRoomPassword",
                table: "Users",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "CanSendGlobalMessage",
                table: "Users",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "CanUpdateRadio",
                table: "Users",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "CanUpdateRank",
                table: "Users",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "CanUpdateRoom",
                table: "Users",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "CanUpdateSetting",
                table: "Users",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "CanUpdateUser",
                table: "Users",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CanBanUser",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "CanChangeUserLevel",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "CanChangeUserRank",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "CanClearChat",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "CanCreateRank",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "CanCreateRoom",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "CanDeleteRank",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "CanDeleteRoom",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "CanDeleteUser",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "CanEditBadWords",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "CanInvisible",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "CanKickFromRoom",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "CanKickFromSystem",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "CanMoveUser",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "CanResetSystem",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "CanSeeAdminPanel",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "CanSeeBotPanel",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "CanSeeLoginLogs",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "CanSeeRoomPassword",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "CanSendGlobalMessage",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "CanUpdateRadio",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "CanUpdateRank",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "CanUpdateRoom",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "CanUpdateSetting",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "CanUpdateUser",
                table: "Users");
        }
    }
}
