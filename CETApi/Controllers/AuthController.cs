using CETApi.DTOs;
using DataAccess.Entities;
using DataAccess.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace CETApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IUserRepository _userRepository;
        private readonly IConfiguration _configuration;
        public AuthController(IUserRepository userRepository, IConfiguration configuration)
        {
            _userRepository = userRepository;
            _configuration = configuration;
        }

        [HttpPost("register")]
        [AllowAnonymous]
        public IActionResult Register(RegisterDto registerDto)
        {
            try
            {
                if(_userRepository.GetUser(registerDto.Email) != null)
                {
                    return Conflict(new
                    {
                        message = "Email already exists."
                    });
                }

                _userRepository.RegisterUser(new()
                {
                    FirstName = registerDto.FirstName,
                    LastName = registerDto.LastName,
                    Email = registerDto.Email,
                    Password = registerDto.Password,
                });

                return Ok(new
                {
                    message = "Registration successful."
                });
            }

            catch (Exception)
            {
                return StatusCode(500, new
                {
                    message = "Failed to register user."
                });
            }
        }


        [HttpPost("login")]
        [AllowAnonymous]
        public IActionResult Login(LoginDto loginDto)
        {
            try
            {
                User? user = _userRepository.ValidateUser(loginDto.Email, loginDto.Password);

                if(user is null)
                {
                    return Unauthorized(new
                    {
                        message = "Invalid email or password."
                    });
                }

                string token = GenerateJwtToken(user);
                

                return Ok(new LoginResponseDto()
                {
                    Token = token,
                    User = new UserProfileResponseDto
                    {
                        FirstName = user.FirstName,
                        LastName= user.LastName,
                        Email= user.Email,
                    }

                });
            }

            catch(Exception)
            {
                return StatusCode(500, new
                {
                    message = "Failed to login user."
                });
            }
        }

        private string GenerateJwtToken(User user)
        {
            List<Claim> claims = new()
            {
                new(ClaimTypes.NameIdentifier, user.UserId.ToString()),
                new(ClaimTypes.Email, user.Email),
            };

            SymmetricSecurityKey key = new(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]!));

            SigningCredentials credentials = new(key, SecurityAlgorithms.HmacSha256);

            JwtSecurityToken token = new(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(30),
                signingCredentials: credentials
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
