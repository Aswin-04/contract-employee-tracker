using DataAccess.Data;
using DataAccess.Entities;
using DataAccess.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.Repositories
{
    public class EmployeeRepository : IEmployeeRepository
    {
        private readonly CETDbContext _dbContext;

        public EmployeeRepository(CETDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public void AddEmployee(Employee employee)
        {
            _dbContext.Employees.Add(employee);
            _dbContext.SaveChanges();
        }

        public List<Employee> GetAllEmployees()
        {
            return _dbContext.Employees.ToList();
        }

        public void UpdateEmployee(Employee updatedEmployee)
        {
            ArgumentNullException.ThrowIfNull(updatedEmployee);

            Employee? employee = _dbContext.Employees.Find(updatedEmployee.EmployeeId);

            if (employee is null)
                throw new EmployeeNotFoundException($"Employee with ID {updatedEmployee.EmployeeId} doesn't exist.");

            employee.FullName = updatedEmployee.FullName;
            employee.Address = updatedEmployee.Address;
            employee.Phone = updatedEmployee.Phone;
            employee.Company = updatedEmployee.Company;
            employee.JoinDate = updatedEmployee.JoinDate;
            employee.Experience = updatedEmployee.Experience;
            employee.CareerLevel = updatedEmployee.CareerLevel;
            employee.Skill = updatedEmployee.Skill;
            employee.OffShoreStartDate  = updatedEmployee.OffShoreStartDate;
            employee.OffShoreEndDate = updatedEmployee.OffShoreEndDate;

            _dbContext.SaveChanges();
        }

        public void DeleteEmployee(int id)
        {
            Employee? employee = _dbContext.Employees.Find(id);

            if (employee is null)
                throw new EmployeeNotFoundException($"Employee with ID {id} doesn't exist.");

            _dbContext.Employees.Remove(employee);
            _dbContext.SaveChanges();
        }

        public Employee? GetEmployeeById(int id)
        {
            return _dbContext.Employees.Find(id);
        }

        public List<Employee> SearchEmployees(string searchTerm)
        {
            searchTerm = searchTerm.Trim();
            if(string.IsNullOrWhiteSpace(searchTerm))
            {
                return GetAllEmployees();
            }

            return _dbContext.Employees.FromSqlInterpolated($"EXEC SearchEmployees @SearchTerm={searchTerm}").ToList();
        }
    }
}
