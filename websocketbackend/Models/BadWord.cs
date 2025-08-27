using System.ComponentModel.DataAnnotations;

namespace websocketbackend.Models
{
    public class BadWord : BaseEntity
    {
        [Key]

        public int Id { get; set; }

        public String? Key { get; set; }

    }
}
