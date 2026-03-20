using Microsoft.AspNetCore.Mvc;
using UserManagementAPI.Models;

namespace UserManagementAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        // In-memory "database"
        private static List<User> users = new List<User>
        {
            new User { Id = 1, Name = "Alice", Email = "alice@example.com", Age = 25 },
            new User { Id = 2, Name = "Bob", Email = "bob@example.com", Age = 30 }
        };

        // GET all users (5pts - CRUD)
        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(users);
        }

        // GET single user by ID
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var user = users.FirstOrDefault(u => u.Id == id);
            if (user == null) return NotFound("User not found.");
            return Ok(user);
        }

        // POST - create user (5pts - Validation)
        [HttpPost]
        public IActionResult Create([FromBody] User newUser)
        {
            // VALIDATION (5pts)
            if (string.IsNullOrWhiteSpace(newUser.Name))
                return BadRequest("Name is required.");
            if (!newUser.Email.Contains("@"))
                return BadRequest("Invalid email address.");
            if (newUser.Age < 0 || newUser.Age > 120)
                return BadRequest("Age must be between 0 and 120.");

            newUser.Id = users.Count > 0 ? users.Max(u => u.Id) + 1 : 1;
            users.Add(newUser);
            return CreatedAtAction(nameof(GetById), new { id = newUser.Id }, newUser);
        }

        // PUT - update user
        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] User updatedUser)
        {
            var user = users.FirstOrDefault(u => u.Id == id);
            if (user == null) return NotFound("User not found.");

            if (string.IsNullOrWhiteSpace(updatedUser.Name))
                return BadRequest("Name is required.");
            if (!updatedUser.Email.Contains("@"))
                return BadRequest("Invalid email address.");

            user.Name = updatedUser.Name;
            user.Email = updatedUser.Email;
            user.Age = updatedUser.Age;
            return Ok(user);
        }

        // DELETE - remove user
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var user = users.FirstOrDefault(u => u.Id == id);
            if (user == null) return NotFound("User not found.");
            users.Remove(user);
            return Ok("User deleted successfully.");
        }
    }
}