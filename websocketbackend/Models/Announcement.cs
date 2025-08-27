using System.ComponentModel.DataAnnotations;

namespace websocketbackend.Models
{
    public class Announcement : BaseEntity
    {
        [Key]

        public int Id { get; set; }

        public String? Title { get; set; }
        public String? Description { get; set; }
        public DateTime? FinishDate { get; set; }

    }
}
