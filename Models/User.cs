using System.ComponentModel.DataAnnotations;

namespace UserApiAssignment.Models;

/// <summary>
/// User model representing the data structure for a user.
/// </summary>
public class User
{
    // Unique identifier for the user
    public int Id { get; set; }

    // User's name, required field
    [Required(ErrorMessage = "Name is required.")]
    public string Name { get; set; } = string.Empty;

    // User's email, required and must be a valid email format
    [Required(ErrorMessage = "Email is required.")]
    [EmailAddress(ErrorMessage = "Invalid Email Address format.")]
    public string Email { get; set; } = string.Empty;
}
