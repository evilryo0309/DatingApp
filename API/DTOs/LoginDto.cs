using System.ComponentModel.DataAnnotations;

namespace API.DTOs
{
    public class LoginDto
    {
        [Required(ErrorMessage = "帳號不能空白。")]
        public string? Username { get; set; }

        [Required(ErrorMessage = "密碼不能空白。")]
        public string? Password { get; set; }
    }
}
