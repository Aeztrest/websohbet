using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace websocketbackend.Migrations
{
    /// <inheritdoc />
    public partial class DbFix17 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CanChangeRoomInfo",
                table: "Ranks");

            migrationBuilder.DropColumn(
                name: "CanChangeUserInfo",
                table: "Ranks");

            migrationBuilder.DropColumn(
                name: "CanCloseOpenMessageChat",
                table: "Ranks");

            migrationBuilder.DropColumn(
                name: "CanCloseOpenVoiceChat",
                table: "Ranks");

            migrationBuilder.DropColumn(
                name: "CanKickUser",
                table: "Ranks");

            migrationBuilder.DropColumn(
                name: "CanRemoveUserBan",
                table: "Ranks");

            migrationBuilder.DropColumn(
                name: "CanSeeUserDetail",
                table: "Ranks");

            migrationBuilder.AddColumn<bool>(
                name: "Invisible",
                table: "Users",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "RankId",
                table: "Users",
                type: "int",
                nullable: true);

            migrationBuilder.AlterColumn<bool>(
                name: "CanDeleteRoom",
                table: "Ranks",
                type: "bit",
                nullable: false,
                defaultValue: false,
                oldClrType: typeof(bool),
                oldType: "bit",
                oldNullable: true);

            migrationBuilder.AlterColumn<bool>(
                name: "CanCreateRoom",
                table: "Ranks",
                type: "bit",
                nullable: false,
                defaultValue: false,
                oldClrType: typeof(bool),
                oldType: "bit",
                oldNullable: true);

            migrationBuilder.AlterColumn<bool>(
                name: "CanClearChat",
                table: "Ranks",
                type: "bit",
                nullable: false,
                defaultValue: false,
                oldClrType: typeof(bool),
                oldType: "bit",
                oldNullable: true);

            migrationBuilder.AlterColumn<bool>(
                name: "CanBanUser",
                table: "Ranks",
                type: "bit",
                nullable: false,
                defaultValue: false,
                oldClrType: typeof(bool),
                oldType: "bit",
                oldNullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "CanChangeUserLevel",
                table: "Ranks",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "CanChangeUserRank",
                table: "Ranks",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "CanCreateRank",
                table: "Ranks",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "CanDeleteRank",
                table: "Ranks",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "CanDeleteUser",
                table: "Ranks",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "CanEditBadWords",
                table: "Ranks",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "CanInvisible",
                table: "Ranks",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "CanKickFromRoom",
                table: "Ranks",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "CanKickFromSystem",
                table: "Ranks",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "CanMoveUser",
                table: "Ranks",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "CanResetSystem",
                table: "Ranks",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "CanSeeAdminPanel",
                table: "Ranks",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "CanSeeBotPanel",
                table: "Ranks",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "CanSeeLoginLogs",
                table: "Ranks",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "CanSeeRoomPassword",
                table: "Ranks",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "CanSendGlobalMessage",
                table: "Ranks",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "CanUpdateRadio",
                table: "Ranks",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "CanUpdateRank",
                table: "Ranks",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "CanUpdateRoom",
                table: "Ranks",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "CanUpdateSetting",
                table: "Ranks",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "CanUpdateUser",
                table: "Ranks",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateIndex(
                name: "IX_Users_RankId",
                table: "Users",
                column: "RankId");

            migrationBuilder.AddForeignKey(
                name: "FK_Users_Ranks_RankId",
                table: "Users",
                column: "RankId",
                principalTable: "Ranks",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Users_Ranks_RankId",
                table: "Users");

            migrationBuilder.DropIndex(
                name: "IX_Users_RankId",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "Invisible",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "RankId",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "CanChangeUserLevel",
                table: "Ranks");

            migrationBuilder.DropColumn(
                name: "CanChangeUserRank",
                table: "Ranks");

            migrationBuilder.DropColumn(
                name: "CanCreateRank",
                table: "Ranks");

            migrationBuilder.DropColumn(
                name: "CanDeleteRank",
                table: "Ranks");

            migrationBuilder.DropColumn(
                name: "CanDeleteUser",
                table: "Ranks");

            migrationBuilder.DropColumn(
                name: "CanEditBadWords",
                table: "Ranks");

            migrationBuilder.DropColumn(
                name: "CanInvisible",
                table: "Ranks");

            migrationBuilder.DropColumn(
                name: "CanKickFromRoom",
                table: "Ranks");

            migrationBuilder.DropColumn(
                name: "CanKickFromSystem",
                table: "Ranks");

            migrationBuilder.DropColumn(
                name: "CanMoveUser",
                table: "Ranks");

            migrationBuilder.DropColumn(
                name: "CanResetSystem",
                table: "Ranks");

            migrationBuilder.DropColumn(
                name: "CanSeeAdminPanel",
                table: "Ranks");

            migrationBuilder.DropColumn(
                name: "CanSeeBotPanel",
                table: "Ranks");

            migrationBuilder.DropColumn(
                name: "CanSeeLoginLogs",
                table: "Ranks");

            migrationBuilder.DropColumn(
                name: "CanSeeRoomPassword",
                table: "Ranks");

            migrationBuilder.DropColumn(
                name: "CanSendGlobalMessage",
                table: "Ranks");

            migrationBuilder.DropColumn(
                name: "CanUpdateRadio",
                table: "Ranks");

            migrationBuilder.DropColumn(
                name: "CanUpdateRank",
                table: "Ranks");

            migrationBuilder.DropColumn(
                name: "CanUpdateRoom",
                table: "Ranks");

            migrationBuilder.DropColumn(
                name: "CanUpdateSetting",
                table: "Ranks");

            migrationBuilder.DropColumn(
                name: "CanUpdateUser",
                table: "Ranks");

            migrationBuilder.AlterColumn<bool>(
                name: "CanDeleteRoom",
                table: "Ranks",
                type: "bit",
                nullable: true,
                oldClrType: typeof(bool),
                oldType: "bit");

            migrationBuilder.AlterColumn<bool>(
                name: "CanCreateRoom",
                table: "Ranks",
                type: "bit",
                nullable: true,
                oldClrType: typeof(bool),
                oldType: "bit");

            migrationBuilder.AlterColumn<bool>(
                name: "CanClearChat",
                table: "Ranks",
                type: "bit",
                nullable: true,
                oldClrType: typeof(bool),
                oldType: "bit");

            migrationBuilder.AlterColumn<bool>(
                name: "CanBanUser",
                table: "Ranks",
                type: "bit",
                nullable: true,
                oldClrType: typeof(bool),
                oldType: "bit");

            migrationBuilder.AddColumn<bool>(
                name: "CanChangeRoomInfo",
                table: "Ranks",
                type: "bit",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "CanChangeUserInfo",
                table: "Ranks",
                type: "bit",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "CanCloseOpenMessageChat",
                table: "Ranks",
                type: "bit",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "CanCloseOpenVoiceChat",
                table: "Ranks",
                type: "bit",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "CanKickUser",
                table: "Ranks",
                type: "bit",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "CanRemoveUserBan",
                table: "Ranks",
                type: "bit",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "CanSeeUserDetail",
                table: "Ranks",
                type: "bit",
                nullable: true);
        }
    }
}
