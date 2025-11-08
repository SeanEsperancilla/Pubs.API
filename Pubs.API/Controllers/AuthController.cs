using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;
using Pubs.API.Identity;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Pubs.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly IConfiguration _config;
        private readonly ILogger<AuthController> _logger;

        public AuthController(
            UserManager<AppUser> userManager,
            RoleManager<IdentityRole> roleManager,
            IConfiguration config,
            ILogger<AuthController> logger)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _config = config;
            _logger = logger;
        }

        // POST: /api/auth/register
        [HttpPost("register")]
        [AllowAnonymous]
        public async Task<IActionResult> Register([FromBody] RegisterDto dto)
        {
            if (dto == null) return BadRequest(new { Title = "Request body required" });
            if (string.IsNullOrWhiteSpace(dto.Email) || string.IsNullOrWhiteSpace(dto.Password))
                return BadRequest(new { Title = "Email and Password are required" });

            var user = new AppUser { UserName = dto.Email, Email = dto.Email };
            var createResult = await _userManager.CreateAsync(user, dto.Password);
            if (!createResult.Succeeded)
            {
                var errors = createResult.Errors.Select(e => $"{e.Code}: {e.Description}").ToArray();
                return BadRequest(new { Title = "Registration failed", Errors = errors });
            }

            // If roles provided, ensure roles exist and add user to them
            if (dto.Roles != null && dto.Roles.Any())
            {
                foreach (var role in dto.Roles.Distinct(StringComparer.OrdinalIgnoreCase))
                {
                    if (!await _roleManager.RoleExistsAsync(role))
                    {
                        var roleRes = await _roleManager.CreateAsync(new IdentityRole(role));
                        if (!roleRes.Succeeded)
                        {
                            _logger.LogWarning("Failed to create role {Role}: {Errors}", role, string.Join(';', roleRes.Errors.Select(e => e.Description)));
                        }
                    }
                }

                var addRolesRes = await _userManager.AddToRolesAsync(user, dto.Roles);
                if (!addRolesRes.Succeeded)
                {
                    var errors = addRolesRes.Errors.Select(e => $"{e.Code}: {e.Description}").ToArray();
                    return BadRequest(new { Title = "Failed to assign roles", Errors = errors });
                }
            }

            return Ok(new { Message = "User registered" });
        }

        // POST: /api/auth/login
        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<IActionResult> Login([FromBody] LoginDto dto)
        {
            if (dto == null) return BadRequest(new { Title = "Request body required" });
            if (string.IsNullOrWhiteSpace(dto.Email) || string.IsNullOrWhiteSpace(dto.Password))
                return BadRequest(new { Title = "Email and Password are required" });

            var user = await _userManager.FindByEmailAsync(dto.Email);
            if (user == null)
            {
                _logger.LogInformation("Login failed for {Email} - user not found", dto.Email);
                return Unauthorized(new { Title = "Invalid credentials" });
            }

            var checkPassword = await _userManager.CheckPasswordAsync(user, dto.Password);
            if (!checkPassword)
            {
                _logger.LogInformation("Login failed for {Email} - invalid password", dto.Email);
                return Unauthorized(new { Title = "Invalid credentials" });
            }

            var roles = (await _userManager.GetRolesAsync(user)).ToList();
            var jwt = GenerateJwtToken(user, roles);

            var response = new LoginResponseDto { JwtToken = jwt, Roles = roles };
            return Ok(response);
        }

        private string GenerateJwtToken(AppUser user, IEnumerable<string> roles)
        {
            var jwtCfg = _config.GetSection("Jwt");
            var keyString = jwtCfg["Key"];
            if (string.IsNullOrWhiteSpace(keyString))
                throw new InvalidOperationException("Jwt:Key configuration missing");

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(keyString));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new List<Claim>
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.Id),
                new Claim(JwtRegisteredClaimNames.Email, user.Email ?? string.Empty),
                new Claim(ClaimTypes.Name, user.UserName ?? string.Empty)
            };

            // include role claims
            foreach (var role in roles ?? Enumerable.Empty<string>())
            {
                claims.Add(new Claim(ClaimTypes.Role, role));
            }

            var expiresMinutes = int.TryParse(jwtCfg["ExpiresMinutes"], out var m) ? m : 60;

            var token = new JwtSecurityToken(
                issuer: jwtCfg["Issuer"],
                audience: jwtCfg["Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(expiresMinutes),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }

    // DTOs
    public class RegisterDto
    {
        public string Email { get; set; }
        public string Password { get; set; }
        public List<string> Roles { get; set; } = new();
    }

    public class LoginDto
    {
        public string Email { get; set; }
        public string Password { get; set; }
    }

    public class LoginResponseDto
    {
        public string JwtToken { get; set; }
        public List<string> Roles { get; set; } = new();
    }
}
