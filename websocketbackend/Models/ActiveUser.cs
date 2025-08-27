using System.ComponentModel.DataAnnotations;

namespace websocketbackend.Models
{
    public class ActiveUser : BaseEntity
    {
        [Key]

        public int Id { get; set; }

        public int? RoomId { get; set; }

        public Room? Room { get; set; }

        public int UserId { get; set; }

        public User User { get; set; }

        public bool JoinedVoiceChat { get; set; } = false;

        public bool ListenVoiceChat { get; set; } = false;

        public int? HandNumber { get; set; }

        public String? ConnectionId { get; set; }

        public String? IpAddress { get; set; }

    }
}
