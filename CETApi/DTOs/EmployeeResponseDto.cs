using System.ComponentModel.DataAnnotations;

namespace CETApi.DTOs
{
    public class EmployeeResponseDto
    {
        public string FullName { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Company { get; set; } = string.Empty;
        public DateTime JoinDate { get; set; }
        public decimal Experience { get; set; }
        public string CareerLevel { get; set; } = string.Empty;
        public string Skill { get; set; } = string.Empty;
        public DateTime OffShoreStartDate { get; set; }
        public DateTime OffShoreEndDate { get; set; }
    }
}
