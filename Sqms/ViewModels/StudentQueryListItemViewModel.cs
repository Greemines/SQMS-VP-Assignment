using Sqms.Models;

namespace Sqms.ViewModels;

public class StudentQueryListItemViewModel
{
    public int Id { get; set; }

    public string Title { get; set; } = string.Empty;

    public string CategoryName { get; set; } = string.Empty;

    public string? DepartmentName { get; set; }

    public QueryStatus Status { get; set; }

    public QueryPriority Priority { get; set; }

    public DateTime CreatedOn { get; set; }
}