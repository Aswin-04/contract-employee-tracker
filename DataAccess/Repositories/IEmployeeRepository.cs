using DataAccess.Entities;

namespace DataAccess.Repositories
{
    public interface IEmployeeRepository
    {
        void AddEmployee(Employee employee);
        List<Employee> GetAllEmployees();
        void UpdateEmployee(Employee employee);
        void DeleteEmployee(int id);
        Employee? GetEmployeeById(int id);
        List<Employee> SearchEmployees(string searchTerm);
    }
}
