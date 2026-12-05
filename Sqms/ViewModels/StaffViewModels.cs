using System.ComponentModel.DataAnnotations;
using Sqms.Models;

namespace Sqms.ViewModels;

public class StaffQueryListItemViewModel
{
    public int Id { get; set; }

    public string Title { get; set; } = string.Empty;

    public string StudentName { get; set; } = string.Empty;

    public string CategoryName { get; set; } = string.Empty;

    public string? AssignedStaffName { get; set; }

    public QueryStatus Status { get; set; }

    public QueryPriority Priority { get; set; }

    public DateTime CreatedOn { get; set; }
}

public class StaffQueryListViewModel
{
    public bool HasDepartment { get; set; }

    public string DepartmentName { get; set; } = string.Empty;

    public int OpenCount { get; set; }

    public QueryStatus? Status { get; set; }

    public QueryPriority? Priority { get; set; }

    public List<StaffQueryListItemViewModel> Items { get; set; } = new List<StaffQueryListItemViewModel>();
}

public class StaffQueryDetailsViewModel
{
    public int Id { get; set; }

    public string Title { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public string StudentName { get; set; } = string.Empty;

    public string? StudentRegistrationNo { get; set; }

    public string CategoryName { get; set; } = string.Empty;

    public string? AssignedStaffName { get; set; }

    public QueryStatus Status { get; set; }

    public QueryPriority Priority { get; set; }

    public DateTime CreatedOn { get; set; }

    public List<AdminResponseItemViewModel> Responses { get; set; } = new List<AdminResponseItemViewModel>();

    public bool CanWork => Status != QueryStatus.Closed;
}

public class StaffReplyViewModel
{
    public int QueryId { get; set; }

    [Required(ErrorMessage = "Message is required")]
    [StringLength(2000, MinimumLength = 2, ErrorMessage = "Message must be between 2 and 2000 characters")]
    public string Message { get; set; } = string.Empty;

    public bool IsInternalNote { get; set; }
}