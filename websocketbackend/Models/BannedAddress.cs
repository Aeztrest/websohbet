using System.ComponentModel.DataAnnotations;

namespace websocketbackend.Models
{
    public class BannedAddress : BaseEntity
    {
        [Key]

        public int Id { get; set; }

        public String? IpAddress { get; set; }

    }
}
