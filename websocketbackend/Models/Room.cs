using System.ComponentModel.DataAnnotations;

namespace websocketbackend.Models
{
    public class Room : BaseEntity
    {
        [Key]

        public int Id { get; set; }

        public String? Name { get; set; }

        public String? Description { get; set; }

        public String? Password { get; set; }

        public String? Background { get; set; }

        public int? UserId { get; set; }

        public User? User { get; set; }

        public bool? CanGuestsLogin { get; set; } = true;

        public bool? ChatOpen { get; set; } = true;

        public bool? CanFileSend { get; set; } = true;

        public bool? RadioOpen { get; set; } = true;

        public String? AgoraToken { get; set; }

        public int ActiveCount { get; set; } = 0;

        public int Index { get; set; } = 1;

    }
}
