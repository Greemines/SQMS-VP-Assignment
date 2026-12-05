using System.ComponentModel.DataAnnotations;

namespace Sqms.Models;

public class Query
{
    public int Id { get; set; }

    [Required]
    [StringLength(150)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [StringLength(2000)]
    public string Description { get; set; } = string.Empty;

    public QueryStatus Status { get; set; } = QueryStatus.Submitted;

    public QueryPriority Priority { get; set; } = QueryPriority.Medium;

    public DateTime CreatedOn { get; set; } = DateTime.UtcNow;

    public int ReopenCount { get; set; }

    [Required]
    public string StudentId { get; set; } = string.Empty;

    public ApplicationUser? Student { get; set; }

    public int CategoryId { get; set; }

    public QueryCategory? Category { get; set; }

    public int? DepartmentId { get; set; }

    public Department? Department { get; set; }

    public string? AssignedStaffId { get; set; }

    public ApplicationUser? AssignedStaff { get; set; }

    public ICollection<QueryResponse> Responses { get; set; } = new List<QueryResponse>();
}