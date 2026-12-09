using System.ComponentModel.DataAnnotations;

namespace MyBackend.DTO.User
{
    public class UserLoginDto
    {
        
        public string Email { get; set; } = string.Empty;

       
        public string Password { get; set; } = string.Empty;
    }
}