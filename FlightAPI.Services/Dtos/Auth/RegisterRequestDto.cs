using System.ComponentModel.DataAnnotations;

namespace FlightAPI.Services.Dtos.Auth // <-- Namespace đúng
{
    public class RegisterRequestDto // <-- Class là PUBLIC
    {
        [Required] public string Username { get; set; }
        [Required][EmailAddress] public string Email { get; set; }
        [Required] public string FullName { get; set; }

        [Required]
        [StringLength(10, MinimumLength = 10, ErrorMessage = "Số điện thoại phải có 10 ký tự.")]
        [Phone] // Annotation này kiểm tra định dạng số điện thoại cơ bản
        public string Phone { get; set; } = null!;
        [Required] public string Password { get; set; }
    }
}