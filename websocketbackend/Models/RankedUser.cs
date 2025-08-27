using System.ComponentModel.DataAnnotations;

namespace websocketbackend.Models
{
    public class RankedUser : BaseEntity
    {
        [Key]

        public int Id { get; set; }

        public int? UserId { get; set; }

        public User? User { get; set; }

        public int? RankId { get; set; }

        public Rank? Rank { get; set; }

        public int? RoomId { get; set; }

        public Room? Room { get; set; }

    }
}
