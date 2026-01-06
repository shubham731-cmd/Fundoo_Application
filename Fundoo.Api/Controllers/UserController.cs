using Fundoo_BusinessLogicLayer.Helpers;
using Fundoo_BusinessLogicLayer.Interfaces;
using Fundoo_BusinessLogicLayer.Services;
using Fundoo_ModelLayer.DTOs;
using Fundoo_ModelLayer.Models;
using Microsoft.AspNetCore.Mvc;
using System.IdentityModel.Tokens.Jwt;

namespace Fundoo.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        private readonly IUserService _service;
        private readonly JwtHelper _jwtHelper;

        public UserController(IUserService service, JwtHelper jwtHelper)
        {
            _service = service;
            _jwtHelper = jwtHelper;
        }

        [HttpPost("register")]
        public IActionResult Register(RegisterUserDto dto)
        {
            var user = new User()
            {
                Name = dto.Name,
                Email = dto.Email,
                Password = dto.Password
            };

            _service.Register(user);
            return Ok("User registered successfully");
        }

        [HttpPost("login")]
        public IActionResult Login(LoginUserDto dto)
        {
            var user = _service.Login(dto.Email, dto.Password);

            if (user == null)
                return NotFound("Invalid email or password");

            // Generate JWT token
            var token = _jwtHelper.GenerateToken(user.Id, user.Email);

            return Ok(new
            {
                message = "Login successful",
                token
            });
        }

        [HttpPost("forgot-password")]
        public IActionResult ForgotPassword(string email)
        {
            bool result = _service.ForgotPassword(email);

            if (!result) return NotFound("User not found");

            return Ok("Reset password email sent");
        }

    }
}
