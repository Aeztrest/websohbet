using System.ComponentModel.DataAnnotations;

namespace websocketbackend.Models
{
    public class InvisibleUser : BaseEntity
    {
        [Key]

        public int Id { get; set; }

        public int? UserId { get; set; }

        public User? User { get; set; }

        public int? SecondUserId { get; set; }

        public String? SecondUser { get; set; }

    }
}
