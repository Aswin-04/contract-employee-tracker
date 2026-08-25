using System.ComponentModel.DataAnnotations;

namespace CETPortal.ViewModels
{
    public class EmployeeViewModel
    {
        public int EmployeeId { get; set; }

        [Required]
        [StringLength(50)]
        [RegularExpression(
            @"^[a-zA-Z ]+$", 
            ErrorMessage = "Name can contain only letters and spaces."
        )]
        public string FullName { get; set; } = string.Empty;

        [Required]
        [StringLength(200)]
        public string Address { get; set; } = string.Empty;

        [Required]
        [StringLength(13)]
        [RegularExpression(
            @"^\d{10}$", 
            ErrorMessage = "Phone number must contain exactly 10 digits."
        )]
        public string Phone { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string Company { get; set; } = string.Empty;

        [Required]
        [DataType(DataType.Date)]
        public DateTime JoinDate { get; set; }

        [Required]
        [Range(1, 99.99, ErrorMessage = "Experience must be at least 1 year.")]
        public decimal Experience { get; set; }

        [Required]
        [StringLength(20)]
        public string CareerLevel { get; set; } = string.Empty;

        [Required]
        [StringLength(200)]
        public string Skill { get; set; } = string.Empty;

        [Required]
        [DataType(DataType.Date)]
        public DateTime OffShoreStartDate { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime OffShoreEndDate { get; set; }
    }
}
