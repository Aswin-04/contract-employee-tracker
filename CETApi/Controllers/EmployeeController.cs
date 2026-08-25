using CETApi.DTOs;
using DataAccess.Entities;
using DataAccess.Exceptions;
using DataAccess.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CETApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class EmployeeController : ControllerBase
    {
        private readonly IEmployeeRepository _employeeRepository;
        public EmployeeController(IEmployeeRepository employeeRepository) 
        {
            _employeeRepository = employeeRepository;
        }

        [HttpGet]
        public IActionResult GetEmployees(string? searchTerm)
        {
            try
            {
                List<Employee> employees;

                if(string.IsNullOrWhiteSpace(searchTerm))
                {
                    employees = _employeeRepository.GetAllEmployees();
                }

                else
                {
                    searchTerm = searchTerm.Trim();
                    employees = _employeeRepository.SearchEmployees(searchTerm);
                }


                List<EmployeeListResponseDto> response = employees
                    .Select(e => new EmployeeListResponseDto
                    {
                        EmployeeId = e.EmployeeId,
                        FullName = e.FullName,
                        Company = e.Company,
                        CareerLevel = e.CareerLevel,
                        Experience = e.Experience,
                    })
                    .ToList();

                return Ok(response);
            }

            catch (Exception)
            {
                return StatusCode(500, new
                {
                    message = "Failed to retrieve employees."
                });
            }
        }

        [HttpPost]
        public IActionResult Create(EmployeeRequestDto request)
        {
            try
            {
                Employee employee = ToEmployee(request);
                _employeeRepository.AddEmployee(employee);

                return Ok(new
                {
                    message = "Employee created successfully."
                });
            }

            catch (Exception)
            {
                return StatusCode(500, new
                {
                    message = "Failed to create employee."
                });
            }
        }

        [HttpPut("{id}")]
        public IActionResult Edit(int id, EmployeeRequestDto request)
        {
            try
            {
                Employee employee = ToEmployee(request);
                employee.EmployeeId = id;

                _employeeRepository.UpdateEmployee(employee);

                return Ok(new
                {
                    message = "Employee updated successfully."
                });
            }

            catch(EmployeeNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }

            catch (Exception)
            {
                return StatusCode(500, new
                {
                    message = "Failed to update employee."
                });

            }
        }

        [HttpGet("{id}")]
        public IActionResult GetEmployee(int id)
        {
            try
            {
                Employee? employee = _employeeRepository.GetEmployeeById(id);

                if (employee is null)
                    return NotFound();

                EmployeeResponseDto response = new EmployeeResponseDto()
                {
                    FullName = employee.FullName,
                    Address = employee.Address,
                    Company = employee.Company,
                    Phone = employee.Phone,
                    JoinDate = employee.JoinDate,
                    Experience = employee.Experience,
                    CareerLevel = employee.CareerLevel,
                    Skill = employee.Skill,
                    OffShoreStartDate = employee.OffShoreStartDate,
                    OffShoreEndDate = employee.OffShoreEndDate,
                };

                return Ok(response);
            }

            catch(Exception)
            {
                return StatusCode(500, new
                {
                    message = "Failed to retrieve employee details."
                });
            }
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            try
            {
                _employeeRepository.DeleteEmployee(id);

                return Ok(new
                {
                    message = "Employee deleted successfully."
                });
            }

            catch(EmployeeNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }

            catch (Exception)
            {
                return StatusCode(500, new { message = "Failed to delete employee." });
            }
        }

        private Employee ToEmployee(EmployeeRequestDto employeeRequestDto)
        {
            return new()
            {
                FullName = employeeRequestDto.FullName,
                Address = employeeRequestDto.Address,
                Phone = employeeRequestDto.Phone,
                Company = employeeRequestDto.Company,
                JoinDate = employeeRequestDto.JoinDate!.Value,
                Experience = employeeRequestDto.Experience,
                CareerLevel= employeeRequestDto.CareerLevel,
                Skill = employeeRequestDto.Skill,
                OffShoreStartDate = employeeRequestDto.OffShoreStartDate!.Value,
                OffShoreEndDate = employeeRequestDto.OffShoreEndDate!.Value
            };
        }
    }
}
