using System.ComponentModel.DataAnnotations;

namespace CarSwipe.API.DTOS
{
    public class RegisterDTO
    {
        [Required]
        public string? Name {  get; set; } = string.Empty;
        [Required]
        [EmailAddress(ErrorMessage = "Hibás e-mail cím")]
        public string? Email { get; set; } = string.Empty;
        [Required]
        [MinLength(8, ErrorMessage = "A jelszó legalább 8 karakter legyen")]
        public string? Password { get; set; } = string.Empty;

    }
}
