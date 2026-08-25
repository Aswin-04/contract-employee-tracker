namespace CETApi.DTOs
{
    public class EmployeeListResponseDto
    {
        public int EmployeeId { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Company { get; set; } = string.Empty;
        public string CareerLevel { get; set; } = string.Empty;
        public decimal Experience { get; set; }
    }
}
