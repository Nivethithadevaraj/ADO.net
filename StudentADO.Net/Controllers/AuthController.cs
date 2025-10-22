using Microsoft.AspNetCore.Mvc;
using StudentADO.Net.Model;
using StudentADO.Net.Model.Auth;
using StudentADO.Net.Security;

namespace StudentADO.Net.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        [HttpPost("register")]
        public IActionResult Register([FromBody] AppUser payload)
        {
            if (payload == null || string.IsNullOrWhiteSpace(payload.Email) || string.IsNullOrWhiteSpace(payload.Name))
                return BadRequest("Invalid payload");

            var existing = AppUser.GetByEmail(payload.Email);
            if (existing != null) return Conflict("Email already registered");

            var plain = payload.PasswordHash ?? "12345";
            payload.PasswordHash = PasswordHasher.Hash(plain);

            // ensure defaults
            if (payload.DateOfBirth == DateTime.MinValue) payload.DateOfBirth = DateTime.UtcNow.Date;

            var newId = AppUser.Create(payload);
            return Ok(new { message = "Registered", userId = newId });
        }

        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginRequest req)
        {
            if (req == null || string.IsNullOrWhiteSpace(req.Email) || string.IsNullOrWhiteSpace(req.Password))
                return BadRequest("Invalid credentials");

            var user = AppUser.GetByEmail(req.Email);
            if (user == null) return Unauthorized("Invalid email or password");

            var verified = PasswordHasher.Verify(req.Password, user.PasswordHash);
            if (!verified) return Unauthorized("Invalid email or password");

            var token = JwtTokenGenerator.GenerateToken(user.UserId, user.Email, user.Role, user.Name);

            return Ok(new { token = token, role = user.Role, name = user.Name, userId = user.UserId });
        }
    }
}
