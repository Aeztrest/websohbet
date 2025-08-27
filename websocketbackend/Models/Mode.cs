using System.ComponentModel.DataAnnotations;

namespace websocketbackend.Models
{
    public class Mode : BaseEntity
    {
        [Key]

        public int Id { get; set; }

        public String? Name { get; set; }

    }
}
