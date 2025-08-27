using System.ComponentModel.DataAnnotations;

namespace websocketbackend.Models
{
    public class Setting : BaseEntity
    {
        [Key]

        public int Id { get; set; }

        public String? Privacy { get; set; }

        public String? Rules { get; set; }

        public String? Logo { get; set; }

        public String? Radio { get; set; }

        public String? MaleProfile { get; set; }

        public String? FemaleProfile { get; set; }

        public int? RoomId { get; set; }

        public Room? Room { get; set; }

        public bool JustUsers { get; set; } = false;

        public bool GuestSafetyMode { get; set; } = false;

        public bool CanGuestsSendPrivateMessage { get; set; } = false;
        public bool CanMembersSendPrivateMessage { get; set; } = false;
        public bool CanMembersSendAddFriend { get; set; } = false;
        public bool CanMembersSendInvite { get; set; } = false;


    }
}
