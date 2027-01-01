using System.ComponentModel.DataAnnotations;

namespace KangUMS.Core;



public class Customer
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Name is required.")]
    [StringLength(100, ErrorMessage = "Name must be at most 100 characters.")]
    public required string Name { get; set; }

    [Required(ErrorMessage = "Email is required.")]
    [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
    [StringLength(150, ErrorMessage = "Email must be at most 150 characters.")]
    public required string Email { get; set; }

    [StringLength(30, ErrorMessage = "Phone must be at most 30 characters.")]
    public string? Phone { get; set; }
}
