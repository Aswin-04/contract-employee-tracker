using CETApp.ViewModels;
using DataAccess.Entities;
using DataAccess.Exceptions;
using DataAccess.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace CETApp.Controllers
{
    public class CETController : Controller
    {
        private readonly IEmployeeRepository _employeeRepository;

        private bool IsUserLoggedIn =>
            HttpContext.Session.GetInt32("UserId") is not null;

        private static EmployeeViewModel ToViewModel(Employee employee)
        {
            return new()
            {
                EmployeeId = employee.EmployeeId,
                FullName = employee.FullName,
                Address = employee.Address,
                Phone = employee.Phone.Substring(3),
                Company = employee.Company,
                JoinDate = employee.JoinDate,
                Experience = employee.Experience,
                CareerLevel = employee.CareerLevel,
                Skill = employee.Skill,
                OffShoreStartDate = employee.OffShoreStartDate,
                OffShoreEndDate = employee.OffShoreEndDate,
            };
        }

        public CETController(IEmployeeRepository employeeRepository)
        {
            _employeeRepository = employeeRepository;
        }

        public IActionResult Index(string? searchTerm)
        {
            if(!IsUserLoggedIn)
            {
                return RedirectToAction("Login", "User");
            }

            List<Employee> employees;

            if (string.IsNullOrWhiteSpace(searchTerm))
            {
                employees = _employeeRepository.GetAllEmployees();
            }

            else
            {
                searchTerm = searchTerm.Trim();
                employees = _employeeRepository.SearchEmployees(searchTerm);
            }

            return View(employees);
        }

        public IActionResult Create()
        {
            if(!IsUserLoggedIn)
            {
                return RedirectToAction("Login", "User");
            }

            return View();
        }

        [HttpPost]
        public IActionResult Create(EmployeeViewModel model)
        {
            if(!IsUserLoggedIn)
            {
                return RedirectToAction("Login", "User");
            }

            if(!ModelState.IsValid)
            {
                return View(model);
            }

            Employee employee = new()
            {
                FullName = model.FullName,
                Address = model.Address,
                Phone = "+91" + model.Phone,
                Company = model.Company,
                JoinDate = model.JoinDate,
                Experience = model.Experience,
                CareerLevel = model.CareerLevel,
                Skill = model.Skill,
                OffShoreStartDate = model.OffShoreStartDate,
                OffShoreEndDate = model.OffShoreEndDate,
            };

            try
            {
                _employeeRepository.AddEmployee(employee);
                TempData["Success"] = "Employee created successfully.";
                return RedirectToAction("Index");
            }

            catch (Exception)
            {
                ModelState.AddModelError("", "Failed to create employee.");
                return View(model);
            }
        }

        public IActionResult Edit(int id)
        {
            if(!IsUserLoggedIn)
            {
                return RedirectToAction("Login", "User");
            }

            try
            {
                Employee? employee = _employeeRepository.GetEmployeeById(id);

                if(employee is null) 
                    return NotFound();

                return View(ToViewModel(employee));
            }

            catch(Exception)
            {
                TempData["Error"] = "Failed to retrieve employee details.";
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpPost]
        public IActionResult Edit(int id,  EmployeeViewModel model)
        {
            if (!IsUserLoggedIn)
                return RedirectToAction("Login", "User");

            if(id != model.EmployeeId)
                return BadRequest();

            if (!ModelState.IsValid)
                return View(model);

            try
            {
                Employee employee = new()
                {
                    EmployeeId = model.EmployeeId,
                    FullName = model.FullName,
                    Address = model.Address,
                    Phone = "+91" + model.Phone,
                    Company = model.Company,
                    JoinDate = model.JoinDate,
                    Experience = model.Experience,
                    CareerLevel = model.CareerLevel,
                    Skill = model.Skill,
                    OffShoreStartDate = model.OffShoreStartDate,
                    OffShoreEndDate = model.OffShoreEndDate,
                };

                _employeeRepository.UpdateEmployee(employee);
                TempData["Success"] = "Employee details updated successfully";
                return RedirectToAction("Index");
            }

            catch(EmployeeNotFoundException ex)
            {
                TempData["Error"] = ex.Message;
                return RedirectToAction(nameof(Index));
            }

            catch (Exception)
            {
                ModelState.AddModelError("", "Failed to update employee details.");
                return View(model);
            } 
        }

        public IActionResult Details(int id)
        {
            if (!IsUserLoggedIn)
                return RedirectToAction("Login", "User");

            try
            {
                Employee? employee = _employeeRepository.GetEmployeeById(id);

                if (employee is null)
                    return NotFound();

                return View(ToViewModel(employee));
            }

            catch (Exception)
            {
                TempData["Error"] = "Failed to retrieve employee details.";
                return RedirectToAction(nameof(Index));
            }
        }

        public IActionResult Delete(int id)
        {
            if(!IsUserLoggedIn)
            {
                return RedirectToAction("Login", "User");
            }

            try
            {
                Employee? employee = _employeeRepository.GetEmployeeById(id);

                if (employee is null)
                    return NotFound();

                return View(ToViewModel(employee));
            }

            catch (Exception)
            {
                TempData["Error"] = "Failed to retrieve employee details";
                return RedirectToAction("Index");
            }
        }

        [HttpPost]
        public IActionResult DeleteConfirmed(int id)
        {
            if (!IsUserLoggedIn)
                return RedirectToAction("Login", "User");

            try
            {
                _employeeRepository.DeleteEmployee(id);
                TempData["Success"] = "Employee removed successfully.";
                return RedirectToAction("Index");
            }

            catch(EmployeeNotFoundException ex)
            {
                TempData["Error"] = ex.Message;
                return RedirectToAction(nameof(Index));
            }

            catch (Exception)
            {
                TempData["Error"] = "Failed to remove employee.";
                return RedirectToAction(nameof(Delete), new { id });
            }

        }
    }
}
