using System.ComponentModel.DataAnnotations;

namespace websocketbackend.Models
{
    public class User : BaseEntity
    {
        [Key]

        public int Id { get; set; }

        public String? Username { get; set; }

        public String? Bio { get; set; }

        public String? Password { get; set; }

        public int Level { get; set; } = 0;

        public String? Profile { get; set; }

        public String? Os { get; set; }

        public bool? AcceptMessages { get; set; } = true;

        public bool? AcceptFollows { get; set; } = true;

        public bool? AcceptInvites { get; set; } = true;

        public bool? Banned { get; set; } = false;

        public int? BannerId { get; set; }

        public String? BannerUsername { get; set; }

        public bool? IsOnline { get; set; } = false;

        public bool? IsMale { get; set; } = true;

        public bool Invisible { get; set; } = false;

        public int? RankId { get; set; }

        public Rank? Rank { get; set; }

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
