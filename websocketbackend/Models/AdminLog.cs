using System.ComponentModel.DataAnnotations;

namespace websocketbackend.Models
{
    public class AdminLog : BaseEntity
    {
        [Key]

        public int Id { get; set; }

        public int? UserId { get; set; }

        public User? User { get; set; }

        public String? Process { get; set; }

    }
}
