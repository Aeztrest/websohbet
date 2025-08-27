using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore.Metadata;

namespace websocketbackend.Models
{
    public class Rank : BaseEntity
    {
        [Key]

        public int Id { get; set; }

        public String? Name { get; set; }

        public int Level { get; set; } = 1;

        public String Color { get; set; } = "ff443a49";

        public bool CanChangeUserRank { get; set; } = false;

        public bool CanChangeUserLevel { get; set; } = false;

        public bool CanUpdateUser { get; set; } = false;

        public bool CanDeleteUser { get; set; } = false;

        public bool CanUpdateRank { get; set; } = false;

        public bool CanDeleteRank { get; set; } = false;

        public bool CanCreateRank { get; set; } = false;

        public bool CanSeeRoomPassword { get; set; } = false;

        public bool CanUpdateRoom { get; set; } = false;

        public bool CanDeleteRoom { get; set; } = false;

        public bool CanCreateRoom { get; set; } = false;

        public bool CanUpdateRadio { get; set; } = false;

        public bool CanSeeBotPanel { get; set; } = false;

        public bool CanClearChat { get; set; } = false;

        public bool CanMoveUser { get; set; } = false;

        public bool CanSendGlobalMessage { get; set; } = false;

        public bool CanInvisible { get; set; } = false;

        public bool CanKickFromRoom { get; set; } = false;

        public bool CanKickFromSystem { get; set; } = false;

        public bool CanBanUser { get; set; } = false;

        public bool CanSeeLoginLogs { get; set; } = false;

        public bool CanSeeAdminPanel { get; set; } = false;

        public bool CanUpdateSetting { get; set; } = false;

        public bool CanEditBadWords { get; set; } = false;

        public bool CanResetSystem { get; set; } = false;

        public bool CanSeeAdminLogs { get; set; } = false;

        public bool CanEditBots { get; set; } = false;

    }
}
