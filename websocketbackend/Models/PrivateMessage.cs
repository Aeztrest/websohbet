using System.ComponentModel.DataAnnotations;

namespace websocketbackend.Models
{
    public class PrivateMessage : BaseEntity
    {
        [Key]

        public int Id { get; set; }

        public int? UserId { get; set; }

        public User? User { get; set; }

        public int? PrivateChatId { get; set; }

        public PrivateChat? PrivateChat { get; set; }

        public String? Message { get; set; }

        public bool? IsSeen { get; set; } = false;

        public bool? IsFile { get; set; } = false;

    }
}
