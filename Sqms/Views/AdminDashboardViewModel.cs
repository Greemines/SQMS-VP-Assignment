using Sqms.Models;

namespace Sqms.ViewModels;

public class StatusCountItem
{
    public QueryStatus Status { get; set; }

    public int Count { get; set; }
}

public class DepartmentCountItem
{
    public string DepartmentName { get; set; } = string.Empty;

    public int Count { get; set; }
}

public class AdminDashboardViewModel
{
    public int TotalQueries { get; set; }

    public int OpenQueries { get; set; }

    public int UnassignedQueries { get; set; }

    public int TotalStudents { get; set; }

    public int TotalStaff { get; set; }

    public List<StatusCountItem> StatusCounts { get; set; } = new List<StatusCountItem>();

    public List<DepartmentCountItem> DepartmentCounts { get; set; } = new List<DepartmentCountItem>();
}