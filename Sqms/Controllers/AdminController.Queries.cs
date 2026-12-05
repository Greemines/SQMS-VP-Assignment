using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Sqms.Models;
using Sqms.ViewModels;

namespace Sqms.Controllers;

public partial class AdminController
{
    [HttpGet]
    public async Task<IActionResult> Queries(QueryStatus? status, int? departmentId)
    {
        var query = _context.Queries.AsQueryable();

        if (status.HasValue)
        {
            query = query.Where(q => q.Status == status.Value);
        }

        if (departmentId.HasValue)
        {
            if (departmentId.Value == 0)
            {
                query = query.Where(q => q.DepartmentId == null);
            }
            else
            {
                query = query.Where(q => q.DepartmentId == departmentId.Value);
            }
        }

        var model = new AdminQueryListViewModel
        {
            Status = status,
            DepartmentId = departmentId,
            Departments = await _context.Departments
                .OrderBy(d => d.Name)
                .Select(d => new SelectListItem { Value = d.Id.ToString(), Text = d.Name })
                .ToListAsync(),
            Items = await query
                .OrderByDescending(q => q.CreatedOn)
                .Select(q => new AdminQueryListItemViewModel
                {
                    Id = q.Id,
                    Title = q.Title,
                    StudentName = q.Student!.FullName,
                    CategoryName = q.Category!.Name,
                    DepartmentName = q.Department != null ? q.Department.Name : null,
                    AssignedStaffName = q.AssignedStaff != null ? q.AssignedStaff.FullName : null,
                    Status = q.Status,
                    Priority = q.Priority,
                    CreatedOn = q.CreatedOn
                })
                .ToListAsync()
        };

        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> QueryDetails(int id)
    {
        var model = await _context.Queries
            .Where(q => q.Id == id)
            .Select(q => new AdminQueryDetailsViewModel
            {
                Id = q.Id,
                Title = q.Title,
                Description = q.Description,
                StudentName = q.Student!.FullName,
                StudentRegistrationNo = q.Student.RegistrationNo,
                CategoryName = q.Category!.Name,
                DepartmentName = q.Department != null ? q.Department.Name : null,
                AssignedStaffName = q.AssignedStaff != null ? q.AssignedStaff.FullName : null,
                Status = q.Status,
                Priority = q.Priority,
                CreatedOn = q.CreatedOn,
                ReopenCount = q.ReopenCount,
                Assign = new AssignQueryViewModel
                {
                    QueryId = q.Id,
                    DepartmentId = q.DepartmentId ?? 0,
                    AssignedStaffId = q.AssignedStaffId
                },
                Responses = q.Responses
                    .OrderBy(r => r.CreatedOn)
                    .Select(r => new AdminResponseItemViewModel
                    {
                        ResponderName = r.Responder!.FullName,
                        IsInternalNote = r.IsInternalNote,
                        Message = r.Message,
                        CreatedOn = r.CreatedOn
                    })
                    .ToList()
            })
            .FirstOrDefaultAsync();

        if (model == null)
        {
            return NotFound();
        }

        model.Departments = await _context.Departments
            .OrderBy(d => d.Name)
            .Select(d => new SelectListItem { Value = d.Id.ToString(), Text = d.Name })
            .ToListAsync();

        var staffUsers = await _userManager.GetUsersInRoleAsync("Staff");
        var staffIds = staffUsers.Select(u => u.Id).ToList();

        model.StaffMembers = await _context.Users
            .Where(u => staffIds.Contains(u.Id) && u.IsActive)
            .OrderBy(u => u.FullName)
            .Select(u => new SelectListItem
            {
                Value = u.Id,
                Text = u.FullName + " (" + (u.Department != null ? u.Department.Name : "No department") + ")"
            })
            .ToListAsync();

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AssignQuery(AssignQueryViewModel model)
    {
        var query = await _context.Queries.FirstOrDefaultAsync(q => q.Id == model.QueryId);
        if (query == null)
        {
            return NotFound();
        }

        if (query.Status == QueryStatus.Closed)
        {
            TempData["Error"] = "A closed query cannot be assigned.";
            return RedirectToAction(nameof(QueryDetails), new { id = query.Id });
        }

        if (!ModelState.IsValid)
        {
            TempData["Error"] = "Select a department.";
            return RedirectToAction(nameof(QueryDetails), new { id = query.Id });
        }

        var departmentExists = await _context.Departments.AnyAsync(d => d.Id == model.DepartmentId);
        if (!departmentExists)
        {
            TempData["Error"] = "The selected department does not exist.";
            return RedirectToAction(nameof(QueryDetails), new { id = query.Id });
        }

        string? staffId = null;

        if (!string.IsNullOrWhiteSpace(model.AssignedStaffId))
        {
            var staffValid = await _context.Users.AnyAsync(u =>
                u.Id == model.AssignedStaffId &&
                u.DepartmentId == model.DepartmentId &&
                u.IsActive);

            if (!staffValid)
            {
                TempData["Error"] = "The selected staff member does not belong to the selected department.";
                return RedirectToAction(nameof(QueryDetails), new { id = query.Id });
            }

            staffId = model.AssignedStaffId;
        }

        query.DepartmentId = model.DepartmentId;
        query.AssignedStaffId = staffId;

        if (query.Status == QueryStatus.Submitted)
        {
            query.Status = QueryStatus.Assigned;
        }

        await _context.SaveChangesAsync();

        TempData["Success"] = "The query has been assigned.";
        return RedirectToAction(nameof(QueryDetails), new { id = query.Id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CloseQueryAsAdmin(int id)
    {
        var query = await _context.Queries.FirstOrDefaultAsync(q => q.Id == id);
        if (query == null)
        {
            return NotFound();
        }

        if (query.Status == QueryStatus.Closed)
        {
            TempData["Error"] = "This query is already closed.";
            return RedirectToAction(nameof(QueryDetails), new { id });
        }

        query.Status = QueryStatus.Closed;
        await _context.SaveChangesAsync();

        TempData["Success"] = "The query has been closed.";
        return RedirectToAction(nameof(QueryDetails), new { id });
    }
}