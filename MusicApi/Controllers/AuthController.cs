using FinalProject;
using FinalProject.Dtos;
using FinalProject.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using FinalProject.Controllers;

namespace FinalProject.Controllers 
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _auth;

        public AuthController(IAuthService auth)
        {
            _auth = auth;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterDto dto)
        {
            var result = await _auth.RegisterAsync(dto);
            if (!result)
                return BadRequest(ApiResponseExtensions.Fail("Username or Email already exists", null)); 

            return Ok(ApiResponseExtensions.Success(null, "User registered successfully"));
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDto dto)
        {
            var token = await _auth.LoginAsync(dto);
            if (token == null)
                
                return Unauthorized(ApiResponseExtensions.Fail("Invalid credentials", null));

            
            return Ok(ApiResponseExtensions.Success(new { token }, "Login successful"));
        }
    }
}