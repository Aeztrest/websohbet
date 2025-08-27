using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace websocketbackend.Models
{
    public class Bot : BaseEntity
    {
        [Key]

        public int Id { get; set; }

        public int? UserId { get; set; }

        public User? User { get; set; }

        public int? RoomId { get; set; }

        public Room? Room { get; set; }

        public int? ModeId { get; set; }

        public Mode? Mode { get; set; }

        public bool CanSendMessage { get; set; } = true;

        public String? WelcomeMessage { get; set; }

        public bool? LoggedOut { get; set; } = true;

        public bool? IsPhone { get; set; } = false;

    }
}
