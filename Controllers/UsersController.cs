using Microsoft.AspNetCore.Mvc;
using UserManagementAPI.Models;

namespace UserManagementAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private static readonly List<User> _users = new()
    {
        new User { Id = 1, Name = "Alice Johnson", Email = "alice@techhive.com", Department = "HR" },
        new User { Id = 2, Name = "Bob Smith", Email = "bob@techhive.com", Department = "IT" }
    };

    private static readonly object _lock = new();

    // GET: api/users
    [HttpGet]
    public ActionResult<IEnumerable<User>> GetUsers()
    {
        try
        {
            lock (_lock)
            {
                return Ok(_users.ToList());
            }
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "An error occurred while retrieving users.", detail = ex.Message });
        }
    }

    // GET: api/users/1
    [HttpGet("{id}")]
    public ActionResult<User> GetUser(int id)
    {
        try
        {
            if (id <= 0)
                return BadRequest(new { message = "ID must be a positive integer." });

            lock (_lock)
            {
                var user = _users.FirstOrDefault(u => u.Id == id);
                if (user is null)
                    return NotFound(new { message = $"User with ID {id} not found." });

                return Ok(user);
            }
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "An error occurred while retrieving the user.", detail = ex.Message });
        }
    }

    // POST: api/users
    [HttpPost]
    public ActionResult<User> CreateUser(User user)
    {
        try
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            lock (_lock)
            {
                // Check for duplicate email
                if (_users.Any(u => u.Email.Equals(user.Email, StringComparison.OrdinalIgnoreCase)))
                    return Conflict(new { message = $"A user with email '{user.Email}' already exists." });

                user.Id = _users.Count > 0 ? _users.Max(u => u.Id) + 1 : 1;
                _users.Add(user);
            }

            return CreatedAtAction(nameof(GetUser), new { id = user.Id }, user);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "An error occurred while creating the user.", detail = ex.Message });
        }
    }

    // PUT: api/users/1
    [HttpPut("{id}")]
    public ActionResult<User> UpdateUser(int id, User updatedUser)
    {
        try
        {
            if (id <= 0)
                return BadRequest(new { message = "ID must be a positive integer." });

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            lock (_lock)
            {
                var user = _users.FirstOrDefault(u => u.Id == id);
                if (user is null)
                    return NotFound(new { message = $"User with ID {id} not found." });

                // Check for duplicate email (exclude current user)
                if (_users.Any(u => u.Id != id && u.Email.Equals(updatedUser.Email, StringComparison.OrdinalIgnoreCase)))
                    return Conflict(new { message = $"A user with email '{updatedUser.Email}' already exists." });

                user.Name = updatedUser.Name;
                user.Email = updatedUser.Email;
                user.Department = updatedUser.Department;

                return Ok(user);
            }
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "An error occurred while updating the user.", detail = ex.Message });
        }
    }

    // DELETE: api/users/1
    [HttpDelete("{id}")]
    public ActionResult DeleteUser(int id)
    {
        try
        {
            if (id <= 0)
                return BadRequest(new { message = "ID must be a positive integer." });

            lock (_lock)
            {
                var user = _users.FirstOrDefault(u => u.Id == id);
                if (user is null)
                    return NotFound(new { message = $"User with ID {id} not found." });

                _users.Remove(user);
            }

            return NoContent();
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { message = "An error occurred while deleting the user.", detail = ex.Message });
        }
    }
}
