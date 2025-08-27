using System.ComponentModel.DataAnnotations;

namespace websocketbackend.Models
{
    public class LoginLog : BaseEntity
    {
        [Key]

        public int Id { get; set; }

        public int? UserId { get; set; }

        public User? User { get; set; }

        public String? IpAddress { get; set; }

        public String? Os { get; set; }

        public String? Browser { get; set; }

    }
}
