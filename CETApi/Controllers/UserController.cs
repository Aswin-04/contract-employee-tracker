using CETApi.DTOs;
using DataAccess.Entities;
using DataAccess.Exceptions;
using DataAccess.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace CETApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class UserController : ControllerBase
    {
        private readonly IUserRepository _userRepository;
        public UserController(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        [HttpGet("profile")]
        public IActionResult GetProfile()
        {
            string? userEmail = User.FindFirst(ClaimTypes.Email)?.Value;

            if(string.IsNullOrWhiteSpace(userEmail))
            {
                return Unauthorized();
            }

            try
            {
                User? user = _userRepository.GetUser(userEmail);

                if(user is null)
                {
                    return NotFound(new
                    {
                        message = "User not found."
                    });
                }

                UserProfileResponseDto response = new()
                {
                    FirstName = user.FirstName,
                    LastName = user.LastName,
                    Email = user.Email,
                };

                return Ok(response);
            }

            catch (Exception)
            {
                return StatusCode(500, new
                {
                    message = "Failed to retrieve user profile."
                });
            }
        }

        [HttpPut("profile")]
        public IActionResult UpdateProfile(UpdateUserRequestDto request)
        {
            bool success = int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out int userId);

            if(!success)
                return Unauthorized();

            User user = new()
            {
                UserId = userId,
                FirstName = request.FirstName,
                LastName = request.LastName,
                Password = request.Password,
            };

            try
            {
                _userRepository.UpdateUser(user);
                return Ok(new
                {
                    message = "User profile updated successfully."
                });
            }
            
            catch(UserNotFoundException ex)
            {
                return NotFound(new
                {
                    message = ex.Message
                });
            }

            catch(Exception)
            {
                return StatusCode(500, new
                {
                    message = "Failed to update user profile."
                });
            }
        }
    }
}
