using Enquiry.api.DTOs;
using Enquiry.api.Models;
using Enquiry.api.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Org.BouncyCastle.Crypto.Generators;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Enquiry.api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly EnquiryDbContext _context;

        private readonly IConfiguration _configuration;

        private readonly IEmailService _emailService;

        public AuthController(EnquiryDbContext context, IConfiguration configuration, IEmailService emailService)
        {
            _context = context;
            _configuration = configuration;
             _emailService = emailService;
        }

        [HttpPost("register")]

        public async Task<IActionResult> Register(RegisterDto registerDto)
        {
            var existingUser = await _context.Users
                .FirstOrDefaultAsync(x => x.Email == registerDto.Email);

            if (existingUser != null)
            {
                return BadRequest("Email already exists");
            }

            if (registerDto.Password != registerDto.ConfirmPassword)
            {
                return BadRequest(new
                {
                    message = "Passwords do not match"
                });
            }

            User user = new User()
            {
                FullName = registerDto.FullName,
                Email = registerDto.Email,
                //Password = registerDto.Password
                Password = BCrypt.Net.BCrypt.HashPassword(
              registerDto.Password),
                Role = "User"
            };


            _context.Users.Add(user);

            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Registration Successful"
            });
        }

        [HttpPost("login")]

        public async Task<IActionResult> Login(LoginDto loginDto)
        {
            //var user = await _context.Users
            //    .FirstOrDefaultAsync(x =>
            //        x.Email == loginDto.Email &&
            //        x.Password == loginDto.Password);

             var user = await _context.Users
                   .FirstOrDefaultAsync(x =>
                   x.Email == loginDto.Email);

            //if (user == null)
            //{
            //    return Unauthorized("Invalid Email or Password");
            //}

            if (user == null || !BCrypt.Net.BCrypt.Verify(
                   loginDto.Password,
                    user.Password))
            {
                return Unauthorized(new
                {
                    message = "Invalid Email or Password"
                });
            }

            var claims = new[]
            {
        new Claim(ClaimTypes.Name,user.FullName),
        new Claim(ClaimTypes.Email,user.Email),
        new Claim(ClaimTypes.NameIdentifier,user.Id.ToString()),
        new Claim(ClaimTypes.Role,user.Role)
    };

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]));

            var creds = new SigningCredentials(
                key,
                SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: claims,
                expires: DateTime.Now.AddHours(2),
                signingCredentials: creds
            );

            var jwtToken = new JwtSecurityTokenHandler()
                .WriteToken(token);

            return Ok(new
            {
                token = jwtToken,
                role = user.Role,
                name = user.FullName
            });
        }

        [HttpGet("test-email")]
        public async Task<IActionResult> TestEmail()
        {
            await _emailService.SendEmailAsync(
                "gauravsapkal2007@gmail.com",
                "Test Mail",
                "MailKit working successfully");

            return Ok("Email Sent");
        }
    }
}
