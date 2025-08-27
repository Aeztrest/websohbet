using System.ComponentModel.DataAnnotations;

namespace websocketbackend.Models
{
    public class ReportMessage : BaseEntity
    {
        [Key]

        public int Id { get; set; }

        public int? UserId { get; set; }

        public User? User { get; set; }

        public int? RoomMessageId { get; set; }

        public RoomMessage? RoomMessage { get; set; }

        public String? Subject { get; set; }

        public bool? IsClosed { get; set; } = false;

    }
}
