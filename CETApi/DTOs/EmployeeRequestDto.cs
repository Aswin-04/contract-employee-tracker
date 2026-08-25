using System.ComponentModel.DataAnnotations;

namespace CETApi.DTOs
{
    public class EmployeeRequestDto
    {
        [Required]
        [StringLength(50)]
        public string FullName { get; set; } = string.Empty;

        [Required]
        [StringLength(200)]
        public string Address { get; set; } = string.Empty;

        [Required]
        [StringLength(10)]
        [RegularExpression(@"^[6-9][0-9]{9}$", ErrorMessage = "Enter a valid 10-digit Indian mobile number.")]
        public string Phone {  get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string Company { get; set; } = string.Empty;

        [Required]
        public DateTime? JoinDate {  get; set; }

        [Range(1, 99.99, ErrorMessage = "Experience must be between 1 and 99 years.")]
        public decimal Experience { get; set; }

        [Required]
        [StringLength(20)]
        public string CareerLevel {  get; set; } = string.Empty;

        [Required]
        [StringLength(200)]
        public string Skill {  get; set; } = string.Empty;

        [Required]
        public DateTime? OffShoreStartDate { get; set; }

        [Required]
        public DateTime? OffShoreEndDate { get; set; }

    }
}
