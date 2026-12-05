using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Sqms.Models;
using Sqms.ViewModels;

namespace Sqms.Controllers;

public partial class AdminController
{
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var grouped = await _context.Queries
            .GroupBy(q => q.Status)
            .Select(g => new { Status = g.Key, Count = g.Count() })
            .ToListAsync();

        var statusCounts = Enum.GetValues<QueryStatus>()
            .Select(s => new StatusCountItem
            {
                Status = s,
                Count = grouped.Where(g => g.Status == s).Select(g => g.Count).FirstOrDefault()
            })
            .ToList();

        var departmentCounts = await _context.Departments
            .OrderBy(d => d.Name)
            .Select(d => new DepartmentCountItem
            {
                DepartmentName = d.Name,
                Count = d.Queries.Count
            })
            .ToListAsync();

        var students = await _userManager.GetUsersInRoleAsync("Student");
        var staff = await _userManager.GetUsersInRoleAsync("Staff");

        var model = new AdminDashboardViewModel
        {
            TotalQueries = statusCounts.Sum(s => s.Count),
            OpenQueries = statusCounts
                .Where(s => s.Status != QueryStatus.Resolved && s.Status != QueryStatus.Closed)
                .Sum(s => s.Count),
            UnassignedQueries = await _context.Queries.CountAsync(q => q.DepartmentId == null),
            TotalStudents = students.Count,
            TotalStaff = staff.Count,
            StatusCounts = statusCounts,
            DepartmentCounts = departmentCounts
        };

        return View(model);
    }
}