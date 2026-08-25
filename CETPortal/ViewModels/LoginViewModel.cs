using System.ComponentModel.DataAnnotations;

namespace CETPortal.ViewModels
{
    public class LoginViewModel
    {
        [Required]
        [EmailAddress]
        [StringLength(50)]
        public string Email { get; set; } = string.Empty;

        [Required]
        [DataType(DataType.Password)]
        public string Password {  get; set; } = string.Empty;
    }
}
