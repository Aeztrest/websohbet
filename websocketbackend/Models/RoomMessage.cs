using System.ComponentModel.DataAnnotations;

namespace websocketbackend.Models
{
    public class RoomMessage : BaseEntity
    {
        [Key]

        public int Id { get; set; }

        public int? UserId { get; set; }

        public User? User { get; set; }

        public int? RoomId { get; set; }

        public Room? Room { get; set; }

        public String? Message { get; set; }

        public int? MainMessageId { get; set; }

        public String? MainMessage { get; set; }

        // public bool? IsFile { get; set; } = false;

        // public bool? IsSound { get; set; } = false;

        public String? Type { get; set; } // TODO: TEXT - SOUND - FİLE- LİNK

    }
}
