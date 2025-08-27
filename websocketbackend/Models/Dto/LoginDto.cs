using System.ComponentModel.DataAnnotations;

namespace websocketbackend.Models.Dto
{
    public class LoginDto
    {

        public String? Username { get; set; }

        public String? Password { get; set; }

        public String? IpAddress { get; set; }

        public String? Os { get; set; }

    }
}
