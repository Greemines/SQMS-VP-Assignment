using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace Sqms.Models;

public class ApplicationUser : IdentityUser
{
    [Required]
    [StringLength(100)]
    public string FullName { get; set; } = string.Empty;

    [StringLength(30)]
    public string? RegistrationNo { get; set; }

    public int? DepartmentId { get; set; }

    public Department? Department { get; set; }

    public bool IsActive { get; set; } = true;
}