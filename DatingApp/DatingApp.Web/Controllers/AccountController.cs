using DatingApp.BLL.DTOs.Auth;
using DatingApp.BLL.Interfaces;
using DatingApp.DAL.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Cryptography;
using System.Text;

namespace DatingApp.Web.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountController : ControllerBase
    {
        private readonly IAccountService _accountService;
        private readonly IJwtTokenService _jwtTokenService;

        public AccountController(IAccountService accountService, IJwtTokenService jwtTokenService)
        {
            _accountService = accountService;
            _jwtTokenService = jwtTokenService;
        }

        [HttpPost("register")]
        public async Task<ActionResult<AuthResponse>> Register([FromBody] RegisterRequest request)
        {
            if (await _accountService.UserExists(request.UserName))
                return BadRequest("Username is already in use");

            using var hmac = new HMACSHA512();
            var passwordHash = hmac.ComputeHash(Encoding.UTF8.GetBytes(request.Password));
            var passwordSalt = hmac.Key;

            var user = new User
            {
                Name = request.UserName,
                PasswordHash = passwordHash,
                PasswordSalt = passwordSalt
            };

            await _accountService.Register(user);

            var response = new AuthResponse
            {
                UserName = user.Name,
                JwtToken = _jwtTokenService.GenerateToken(user)
            };

            return Ok(response);
        }

        [HttpPost("login")]
        public async Task<ActionResult<AuthResponse>> Login([FromBody] LoginRequest request)
        {
            var user = await _accountService.GetUserByUsername(request.UserName);
            if (user == null)
                return Unauthorized("Invalid username");    // Invalid username or password

            using var hmac = new HMACSHA512(user.PasswordSalt);
            var computedHash = hmac.ComputeHash(Encoding.UTF8.GetBytes(request.Password));

            for (int i = 0; i < computedHash.Length; i++)
            {
                if (computedHash[i] != user.PasswordHash[i])
                    return Unauthorized("Invalid password");    // Invalid username or password
            }

            var response = new AuthResponse
            {
                UserName = user.Name,
                JwtToken = _jwtTokenService.GenerateToken(user)
            };

            return Ok(response);
        }
    }
}
