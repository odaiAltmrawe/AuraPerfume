using System.ComponentModel.DataAnnotations;

namespace AuraPerfume.Services.AuthService.DTOs
{
    public class RegisterDto
    {
        [Required]
        public string FullName { get; set; } = string.Empty;

        [Required, EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required, MinLength(6)]
        public string Password { get; set; } = string.Empty;

        // Role: Customer, Vendor, or Driver
        public string Role { get; set; } = "Customer";
    }
}