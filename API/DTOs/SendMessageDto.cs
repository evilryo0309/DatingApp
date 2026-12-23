using System.ComponentModel.DataAnnotations;

namespace API.DTOs
{
    public class SendMessageDto
    {
        public string? Line { get; set; }

        [Required]
        [StringLength(1000)]
        public string Text { get; set; } = "";
    }
}
