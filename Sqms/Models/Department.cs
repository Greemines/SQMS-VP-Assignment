using System.ComponentModel.DataAnnotations;

namespace Sqms.Models;

public class Department
{
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [StringLength(300)]
    public string? Description { get; set; }

    public ICollection<ApplicationUser> StaffMembers { get; set; } = new List<ApplicationUser>();

    public ICollection<Query> Queries { get; set; } = new List<Query>();
}