using System.ComponentModel.DataAnnotations;

namespace CETApi.DTOs
{
    public class UpdateUserRequestDto
    {
        [Required]
        [StringLength(50)]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string LastName { get; set; } = string.Empty;

        [Required]
        [RegularExpression(
            @"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*\W).{8,}$",
            ErrorMessage = "Password must contain uppercase, lowercase, number, special character and be at least 8 characters."
        )]
        public string Password { get; set; } = string.Empty;
    }
}
