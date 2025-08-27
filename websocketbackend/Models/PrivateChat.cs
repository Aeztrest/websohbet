using System.ComponentModel.DataAnnotations;

namespace websocketbackend.Models
{
    public class PrivateChat : BaseEntity
    {
        [Key]

        public int Id { get; set; }

        public int? UserId { get; set; }

        public User? User { get; set; }

        public int? SecondUserId { get; set; }

        public String? SecondUser { get; set; }

        public String? LastMessage { get; set; }

        public DateTime? LastMessageDate { get; set; }

        public bool LastMessageFile { get; set; } = false;

        public bool LastMessageSeen { get; set; } = false;

        public int LastMessageUserId { get; set; }

    }
}
