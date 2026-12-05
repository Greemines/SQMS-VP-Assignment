using Sqms.Models;

namespace Sqms.ViewModels;

public class QueryDetailsViewModel
{
    public int Id { get; set; }

    public string Title { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public string CategoryName { get; set; } = string.Empty;

    public string? DepartmentName { get; set; }

    public string? AssignedStaffName { get; set; }

    public QueryStatus Status { get; set; }

    public QueryPriority Priority { get; set; }

    public DateTime CreatedOn { get; set; }

    public int ReopenCount { get; set; }

    public List<QueryResponseItemViewModel> Responses { get; set; } = new List<QueryResponseItemViewModel>();

    public AddReplyViewModel NewReply { get; set; } = new AddReplyViewModel();

    public bool CanReply => Status != QueryStatus.Closed;

    public bool CanReopen => Status == QueryStatus.Resolved && ReopenCount < 1;

    public bool CanClose => Status == QueryStatus.Resolved;

    public bool CanEdit => Status == QueryStatus.Submitted;
}

public class QueryResponseItemViewModel
{
    public string ResponderName { get; set; } = string.Empty;

    public bool IsFromStudent { get; set; }

    public string Message { get; set; } = string.Empty;

    public DateTime CreatedOn { get; set; }
}