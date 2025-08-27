using System.ComponentModel.DataAnnotations;

namespace websocketbackend.Models
{
    public class Radio : BaseEntity
    {
        [Key]

        public int Id { get; set; }

        public String? Name { get; set; }

        public String? Url { get; set; }

    }
}
