using System.ComponentModel.DataAnnotations;

namespace websocketbackend.Models.Dto
{
    public class ChangePasswordDto
    {

        public int Id { get; set; }

        public String Password { get; set; }

    }
}
