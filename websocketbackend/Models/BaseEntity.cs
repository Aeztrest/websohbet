namespace websocketbackend.Models
{
    public class BaseEntity
    {
        public bool? IsActive { get; set; } = true;

        public DateTime? CreateTime { get; set; } = DateTime.Now;

    }
}
