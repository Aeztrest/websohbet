using System.ComponentModel.DataAnnotations;
using System.Runtime.ConstrainedExecution;

namespace websocketbackend.Models
{
    public class UserComment : BaseEntity
    {
        [Key]

        public int Id { get; set; }

        public int? UserId { get; set; }

        public User? User { get; set; }

        public int? SecondUserId { get; set; }

        public String? SecondUser { get; set; }

        public String? Comment { get; set; }

        public bool? IsAccepted { get; set; } = false;

    }
}
