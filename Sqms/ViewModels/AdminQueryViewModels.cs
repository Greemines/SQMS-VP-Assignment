using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;
using Sqms.Models;

namespace Sqms.ViewModels;

public class AdminQueryListItemViewModel
{
    public int Id { get; set; }

    public string Title { get; set; } = string.Empty;

    public string StudentName { get; set; } = string.Empty;

    public string CategoryName { get; set; } = string.Empty;

    public string? DepartmentName { get; set; }

    public string? AssignedStaffName { get; set; }

    public QueryStatus Status { get; set; }

    public QueryPriority Priority { get; set; }

    public DateTime CreatedOn { get; set; }
}

public class AdminQueryListViewModel
{
    public QueryStatus? Status { get; set; }

    public int? DepartmentId { get; set; }

    public List<SelectListItem> Departments { get; set; } = new List<SelectListItem>();

    public List<AdminQueryListItemViewModel> Items { get; set; } = new List<AdminQueryListItemViewModel>();
}

public class AssignQueryViewModel
{
    public int QueryId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Select a department")]
    public int DepartmentId { get; set; }

    public string? AssignedStaffId { get; set; }
}

public class AdminResponseItemViewModel
{
    public string ResponderName { get; set; } = string.Empty;

    public bool IsInternalNote { get; set; }

    public string Message { get; set; } = string.Empty;

    public DateTime CreatedOn { get; set; }
}

public class AdminQueryDetailsViewModel
{
    public int Id { get; set; }

    public string Title { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public string StudentName { get; set; } = string.Empty;

    public string? StudentRegistrationNo { get; set; }

    public string CategoryName { get; set; } = string.Empty;

    public string? DepartmentName { get; set; }

    public string? AssignedStaffName { get; set; }

    public QueryStatus Status { get; set; }

    public QueryPriority Priority { get; set; }

    public DateTime CreatedOn { get; set; }

    public int ReopenCount { get; set; }

    public List<AdminResponseItemViewModel> Responses { get; set; } = new List<AdminResponseItemViewModel>();

    public AssignQueryViewModel Assign { get; set; } = new AssignQueryViewModel();

    public List<SelectListItem> Departments { get; set; } = new List<SelectListItem>();

    public List<SelectListItem> StaffMembers { get; set; } = new List<SelectListItem>();

    public bool CanAssign => Status != QueryStatus.Closed;

    public bool CanClose => Status != QueryStatus.Closed;
}