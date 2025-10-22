using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudentADO.Net.Model;
using StudentADO.Net.Security;
using System.Security.Claims;

namespace StudentADO.Net.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        [Authorize(Roles = "Teacher")]
        [HttpGet("all")]
        public IActionResult GetAll()
        {
            try { return Ok(AppUser.GetAll()); }
            catch (Exception ex) { return StatusCode(500, ex.Message); }
        }

        [Authorize]
        [HttpGet("me")]
        public IActionResult Me()
        {
            var email = User.FindFirst("sub")?.Value ?? User.FindFirst(ClaimTypes.Email)?.Value ?? User.FindFirst("email")?.Value;
            if (string.IsNullOrEmpty(email)) return Unauthorized();

            var user = AppUser.GetByEmail(email);
            if (user == null) return NotFound();
            return Ok(user);
        }

        [Authorize(Roles = "Teacher")]
        [HttpPost]
        public IActionResult Create([FromBody] AppUser payload)
        {
            if (payload == null) return BadRequest("Invalid data");
            var exists = AppUser.GetByEmail(payload.Email);
            if (exists != null) return Conflict("Email already exists");
            payload.PasswordHash = PasswordHasher.Hash(payload.PasswordHash ?? "12345");
            var id = AppUser.Create(payload);
            return Ok(new { message = "Created", userId = id });
        }

        [Authorize(Roles = "Teacher")]
        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] AppUser payload)
        {
            if (payload == null) return BadRequest("Invalid payload");
            var existing = AppUser.GetById(id);
            if (existing == null) return NotFound("User not found");

            // update fields
            existing.Name = payload.Name;
            existing.Email = payload.Email;
            existing.Role = payload.Role;
            existing.Designation = payload.Designation;
            existing.Gender = payload.Gender;
            existing.Department = payload.Department;
            existing.PhoneNumber = payload.PhoneNumber;
            existing.Address = payload.Address;
            existing.DateOfBirth = payload.DateOfBirth == DateTime.MinValue ? existing.DateOfBirth : payload.DateOfBirth;
            existing.IsActive = payload.IsActive;
            existing.ProfilePicUrl = payload.ProfilePicUrl;

            bool updatePassword = !string.IsNullOrWhiteSpace(payload.PasswordHash);
            if (updatePassword) existing.PasswordHash = PasswordHasher.Hash(payload.PasswordHash);

            var ok = AppUser.Update(id, existing, updatePassword);
            if (!ok) return StatusCode(500, "Error updating user");
            return Ok(new { message = "Updated" }); 
        }

        [Authorize(Roles = "Teacher")]
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var ok = AppUser.Delete(id);
            if (!ok) return NotFound();
            return Ok(new { message = "Deleted" });
        }
    }
}
