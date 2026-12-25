using System.ComponentModel.DataAnnotations;

namespace API.DTOs
{
    public class RegisterDto
    {
        // A username is part of the address of its page. A blank one passes here, because Required already refuses it.
        [Required(ErrorMessage = "帳號不能空白。")]
        [RegularExpression(@"^(\s*|[\p{L}\p{M}\p{N}_-]+)$", ErrorMessage = "帳號只能用文字、數字、_ 和 -。")]
        public string? Username { get; set; }

        [Required(ErrorMessage = "密碼不能空白。")]
        [StringLength(8, MinimumLength = 4, ErrorMessage = "密碼要四到八個字。")]
        public string? Password { get; set; }

        [Required(ErrorMessage = "稱呼不能空白。")]
        [StringLength(20, ErrorMessage = "稱呼最多二十個字。")]
        public string? KnownAs { get; set; }

        [Required(ErrorMessage = "住的地方不能空白。")]
        public string? City { get; set; }

        [Required(ErrorMessage = "生日不能空白。")]
        public DateTime? DateOfBirth { get; set; }

        [Required(ErrorMessage = "要寫一句話，別人才能接。")]
        public string? Introduction { get; set; }
    }
}
