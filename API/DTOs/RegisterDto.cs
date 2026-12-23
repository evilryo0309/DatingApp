using System.ComponentModel.DataAnnotations;

namespace API.DTOs
{
    public class RegisterDto
    {
        [Required]
        public string? Username { get; set; }

        [Required]
        [StringLength(8, MinimumLength = 4)]
        public string? Password { get; set; }

        [Required]
        [StringLength(20)]
        public string? KnownAs { get; set; }

        [Required]
        public string? City { get; set; }

        [Required]
        public DateTime? DateOfBirth { get; set; }

        [Required]
        public string? Introduction { get; set; }
    }
}
