namespace WebApi.Models.Users;

using System.ComponentModel.DataAnnotations;
using WebApi.Entities;

/// <summary>
/// Model for updating an existing user
/// </summary>
public class UpdateRequest
{
    /// <summary>
    /// User's first name (optional)
    /// </summary>
    /// <example>John</example>
    public string FirstName { get; set; }
    
    /// <summary>
    /// User's last name (optional)
    /// </summary>
    /// <example>Doe</example>
    public string LastName { get; set; }

    /// <summary>
    /// User's email address (optional)
    /// </summary>
    /// <example>john.doe@example.com</example>
    [EmailAddress]
    public string Email { get; set; }


    private string replaceEmptyWithNull(string value)
    {
        return string.IsNullOrEmpty(value) ? null : value;
    }
}