using Microsoft.AspNetCore.Mvc;
using UserApiAssignment.Models;

namespace UserApiAssignment.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    // In-memory storage for users
    // Static so it persists across different HTTP requests during execution
    private static readonly List<User> _users = new List<User>();
    private static int _nextId = 1;

    /// <summary>
    /// GET: api/users
    /// Retrieves all users from the in-memory list.
    /// </summary>
    [HttpGet]
    public ActionResult<IEnumerable<User>> GetAllUsers()
    {
        return Ok(_users);
    }

    /// <summary>
    /// GET: api/users/{id}
    /// Retrieves a specific user by their ID.
    /// </summary>
    [HttpGet("{id}")]
    public ActionResult<User> GetUserById(int id)
    {
        var user = _users.FirstOrDefault(u => u.Id == id);
        
        if (user == null)
        {
            return NotFound($"User with ID {id} not found.");
        }

        return Ok(user);
    }

    /// <summary>
    /// POST: api/users
    /// Creates a new user. Validation is automatically handled by the [ApiController] attribute 
    /// which checks Model State against the data annotations in User.cs.
    /// </summary>
    [HttpPost]
    public ActionResult<User> CreateUser([FromBody] User newUser)
    {
        // Assign auto-incremented ID
        newUser.Id = _nextId++;
        _users.Add(newUser);

        // Return a 201 Created response containing the location to fetch the new user
        return CreatedAtAction(nameof(GetUserById), new { id = newUser.Id }, newUser);
    }

    /// <summary>
    /// PUT: api/users/{id}
    /// Updates an existing user's details.
    /// </summary>
    [HttpPut("{id}")]
    public IActionResult UpdateUser(int id, [FromBody] User updatedUser)
    {
        var existingUser = _users.FirstOrDefault(u => u.Id == id);
        
        if (existingUser == null)
        {
            return NotFound($"User with ID {id} not found.");
        }

        // Update properties
        existingUser.Name = updatedUser.Name;
        existingUser.Email = updatedUser.Email;

        return NoContent(); // 204 No Content for a successful update that returns no body text
    }

    /// <summary>
    /// DELETE: api/users/{id}
    /// Removes a user from the in-memory list by their ID.
    /// </summary>
    [HttpDelete("{id}")]
    public IActionResult DeleteUser(int id)
    {
        var user = _users.FirstOrDefault(u => u.Id == id);
        
        if (user == null)
        {
            return NotFound($"User with ID {id} not found.");
        }

        _users.Remove(user);

        return NoContent(); // 204 No Content for successful deletion
    }
}
