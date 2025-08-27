using System.ComponentModel.DataAnnotations;

namespace websocketbackend.Models
{
    public class AdminMessage : BaseEntity
    {
        [Key]

        public int Id { get; set; }

        public int? UserId { get; set; }

        public User? User { get; set; }

        public String? Who { get; set; }

        public String? Message { get; set; }

    }
}
