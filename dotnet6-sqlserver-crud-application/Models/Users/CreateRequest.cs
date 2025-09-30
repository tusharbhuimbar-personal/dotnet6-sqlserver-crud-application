namespace WebApi.Models.Users;

using System.ComponentModel.DataAnnotations;
using WebApi.Entities;

/// <summary>
/// Model for creating a new user
/// </summary>
public class CreateRequest
{
    /// <summary>
    /// User's first name
    /// </summary>
    /// <example>John</example>
    [Required]
    public string FirstName { get; set; }

    /// <summary>
    /// User's last name
    /// </summary>
    /// <example>Doe</example>
    [Required]
    public string LastName { get; set; }

    /// <summary>
    /// User's email address
    /// </summary>
    /// <example>john.doe@example.com</example>
    [Required]
    [EmailAddress]
    public string Email { get; set; }
}