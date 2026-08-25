using CETPortal.ViewModels;
using DataAccess.Entities;
using DataAccess.Exceptions;
using DataAccess.Repositories;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace CETPortal.Controllers
{
    [Authorize]
    public class UserController : Controller
    {
        private readonly IUserRepository _userRepository;

        public UserController(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        [AllowAnonymous]
        public IActionResult Register()
        {
            
            if (User.Identity?.IsAuthenticated == true)
            {
                return RedirectToAction("Index", "CET");
            }

            return View();
        }

        [AllowAnonymous]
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

        [AllowAnonymous]
        public IActionResult Login()
        {
            if(User.Identity?.IsAuthenticated == true)
            {
                return RedirectToAction("Index", "CET");
            }

            return View();
        }

        [AllowAnonymous]
        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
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

                List<Claim> claims = new()
                {
                    new(ClaimTypes.NameIdentifier, user.UserId.ToString()),
                    new(ClaimTypes.Email, user.Email)
                };

                ClaimsIdentity identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

                ClaimsPrincipal principal = new ClaimsPrincipal(identity);

                await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);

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

            string? userEmail = User.FindFirst(ClaimTypes.Email)?.Value;

            if (string.IsNullOrWhiteSpace(userEmail))
                return Unauthorized();

            User? user = _userRepository.GetUser(userEmail);
            
            if(user is null ) 
                return NotFound();

            UpdateUserViewModel vm = new()
            {
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email,
                Password = string.Empty,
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

            bool success = int.TryParse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value, out int userId);

            if (!success)
                return Unauthorized();

            User user = new()
            {
                UserId = userId,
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
                return RedirectToAction("Index", "CET");

            }

            catch (Exception)
            {
                ModelState.AddModelError("", "Failed to update user.");
                return View(model);
            }
        }

        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction(nameof(Login));
        }
    }
}
