using System.ComponentModel.DataAnnotations;

namespace websocketbackend.Models
{
    public class ReportUser : BaseEntity
    {
        [Key]

        public int Id { get; set; }

        public int? UserId { get; set; }

        public User? User { get; set; }

        public int? SecondUserId { get; set; }

        public String? SecondUser { get; set; }

        public String? Subject { get; set; }

        public bool? IsClosed { get; set; } = false;

    }
}
