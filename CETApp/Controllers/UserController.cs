using CETApp.ViewModels;
using DataAccess.Entities;
using DataAccess.Exceptions;
using DataAccess.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace CETApp.Controllers
{
    public class UserController : Controller
    {
        private readonly IUserRepository _userRepository;

        public UserController(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public IActionResult Register()
        {
            int? userId = HttpContext.Session.GetInt32("UserId");
            if (userId is not null)
            {
                return RedirectToAction("Index", "CET");
            }

            return View();
        }

        [HttpPost]
        public IActionResult Register(RegisterViewModel model)
        {
            if(!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                if(_userRepository.GetUser(model.Email) is not null)
                {
                    ModelState.AddModelError("Email", "Email already exists.");
                    return View(model);
                }

                User user = new()
                {
                    FirstName = model.FirstName,
                    LastName = model.LastName,
                    Email = model.Email,
                    Password = model.Password,
                };

                _userRepository.RegisterUser(user);
                TempData["Success"] = "User register successfully.";
                return RedirectToAction(nameof(Login));
            }

            catch (Exception) 
            {
                ModelState.AddModelError("", "Failed to register user");
                return View(model);
            }
        }

        public IActionResult Login()
        {
            int? userId = HttpContext.Session.GetInt32("UserId");
            if(userId is not null)
            {
                return RedirectToAction("Index", "CET");
            }

            return View();
        }

        [HttpPost]
        public IActionResult Login(LoginViewModel model)
        {
            if(!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                User? user = _userRepository.ValidateUser(model.Email, model.Password);

                if(user is null)
                {
                    ModelState.AddModelError("", "Invalid email or password.");
                    return View(model);
                }

                HttpContext.Session.SetInt32("UserId", user.UserId);
                HttpContext.Session.SetString("Email", user.Email);

                return RedirectToAction("Index", "CET");
            }

            catch (Exception) 
            {
                ModelState.AddModelError("", "Failed to login");
                return View(model);
            }

        }

        public IActionResult EditProfile()
        {
            string? userEmail = HttpContext.Session.GetString("Email");

            if (userEmail is null)
                return RedirectToAction(nameof(Login));


            User? user = _userRepository.GetUser(userEmail);

            if (user is null)
            {
                HttpContext.Session.Clear();
                return RedirectToAction(nameof(Login));
            }
                

            UpdateUserViewModel vm = new()
            {
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email,
                Password = user.Password,
            };

            return View(vm);
        }

        [HttpPost]
        public IActionResult EditProfile(UpdateUserViewModel model)
        {
            if(!ModelState.IsValid)
            {
                return View(model);
            }

            int? userId = HttpContext.Session.GetInt32("UserId");

            if (userId is null)
                return RedirectToAction(nameof(Login));

            User user = new()
            {
                UserId = userId.Value,
                FirstName = model.FirstName,
                LastName = model.LastName,
                Password = model.Password,
            };

            try
            {
                _userRepository.UpdateUser(user);
                TempData["Success"] = "User updated successfully.";
                return RedirectToAction("Index", "CET");
            }

            catch(UserNotFoundException ex)
            {
                TempData["Error"] = ex.Message;
                return RedirectToAction(nameof(Index));
            }

            catch(Exception)
            {
                ModelState.AddModelError("", "Failed to update user.");
                return View(model);
            }
        }

        [HttpPost]
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction(nameof(Login));
        }
    }
}
