namespace DataAccess.Entities
{
    public class Employee
    {
        public int EmployeeId { get; set; }
        public string FullName { get; set; } = null!;
        public string Address { get; set; } = null!;
        public string Phone { get; set; } = null!;
        public string Company {  get; set; } = null!;
        public DateTime JoinDate { get; set; }
        public decimal Experience { get; set; }
        public string CareerLevel { get; set; } = null!;
        public string Skill {  get; set; } = null!;
        public DateTime OffShoreStartDate { get; set; }
        public DateTime OffShoreEndDate { get; set; }
    }
}
