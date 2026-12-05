using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Sqms.Data;
using Sqms.Models;
using Sqms.ViewModels;

namespace Sqms.Controllers;

[Authorize(Roles = "Staff")]
public class StaffController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public StaffController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    [HttpGet]
    public async Task<IActionResult> Index(QueryStatus? status, QueryPriority? priority)
    {
        var staff = await _userManager.GetUserAsync(User);
        var model = new StaffQueryListViewModel { Status = status, Priority = priority };

        if (staff?.DepartmentId == null)
        {
            model.HasDepartment = false;
            return View(model);
        }

        var departmentId = staff.DepartmentId.Value;
        model.HasDepartment = true;

        model.DepartmentName = await _context.Departments
            .Where(d => d.Id == departmentId)
            .Select(d => d.Name)
            .FirstOrDefaultAsync() ?? string.Empty;

        model.OpenCount = await _context.Queries.CountAsync(q =>
            q.DepartmentId == departmentId &&
            q.Status != QueryStatus.Resolved &&
            q.Status != QueryStatus.Closed);

        var query = _context.Queries.Where(q => q.DepartmentId == departmentId);

        if (status.HasValue)
        {
            query = query.Where(q => q.Status == status.Value);
        }

        if (priority.HasValue)
        {
            query = query.Where(q => q.Priority == priority.Value);
        }

        model.Items = await query
            .OrderByDescending(q => q.CreatedOn)
            .Select(q => new StaffQueryListItemViewModel
            {
                Id = q.Id,
                Title = q.Title,
                StudentName = q.Student!.FullName,
                CategoryName = q.Category!.Name,
                AssignedStaffName = q.AssignedStaff != null ? q.AssignedStaff.FullName : null,
                Status = q.Status,
                Priority = q.Priority,
                CreatedOn = q.CreatedOn
            })
            .ToListAsync();

        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var staff = await _userManager.GetUserAsync(User);
        if (staff?.DepartmentId == null)
        {
            return NotFound();
        }

        var departmentId = staff.DepartmentId.Value;

        var model = await _context.Queries
            .Where(q => q.Id == id && q.DepartmentId == departmentId)
            .Select(q => new StaffQueryDetailsViewModel
            {
                Id = q.Id,
                Title = q.Title,
                Description = q.Description,
                StudentName = q.Student!.FullName,
                StudentRegistrationNo = q.Student.RegistrationNo,
                CategoryName = q.Category!.Name,
                AssignedStaffName = q.AssignedStaff != null ? q.AssignedStaff.FullName : null,
                Status = q.Status,
                Priority = q.Priority,
                CreatedOn = q.CreatedOn,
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

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Reply(StaffReplyViewModel model)
    {
        var staff = await _userManager.GetUserAsync(User);
        if (staff == null)
        {
            return Challenge();
        }

        var query = await GetDepartmentQueryAsync(model.QueryId, staff);
        if (query == null)
        {
            return NotFound();
        }

        if (query.Status == QueryStatus.Closed)
        {
            TempData["Error"] = "This query is closed. You cannot add a message.";
            return RedirectToAction(nameof(Details), new { id = query.Id });
        }

        if (!ModelState.IsValid)
        {
            TempData["Error"] = "Message is required and must be between 2 and 2000 characters.";
            return RedirectToAction(nameof(Details), new { id = query.Id });
        }

        _context.QueryResponses.Add(new QueryResponse
        {
            QueryId = query.Id,
            ResponderId = staff.Id,
            Message = model.Message.Trim(),
            IsInternalNote = model.IsInternalNote,
            CreatedOn = DateTime.UtcNow
        });

        if (query.AssignedStaffId == null)
        {
            query.AssignedStaffId = staff.Id;
        }

        if (!model.IsInternalNote && query.Status == QueryStatus.Assigned)
        {
            query.Status = QueryStatus.InProgress;
        }

        await _context.SaveChangesAsync();

        TempData["Success"] = model.IsInternalNote ? "Internal note added." : "Reply sent to the student.";
        return RedirectToAction(nameof(Details), new { id = query.Id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateStatus(int id, QueryStatus newStatus)
    {
        var staff = await _userManager.GetUserAsync(User);
        if (staff == null)
        {
            return Challenge();
        }

        var query = await GetDepartmentQueryAsync(id, staff);
        if (query == null)
        {
            return NotFound();
        }

        if (query.Status == QueryStatus.Closed)
        {
            TempData["Error"] = "This query is closed. Its status cannot be changed.";
            return RedirectToAction(nameof(Details), new { id });
        }

        if (!ModelState.IsValid || (newStatus != QueryStatus.InProgress && newStatus != QueryStatus.Resolved))
        {
            TempData["Error"] = "Staff can set the status only to In Progress or Resolved.";
            return RedirectToAction(nameof(Details), new { id });
        }

        query.Status = newStatus;

        if (query.AssignedStaffId == null)
        {
            query.AssignedStaffId = staff.Id;
        }

        await _context.SaveChangesAsync();

        TempData["Success"] = "Status updated to " + newStatus + ".";
        return RedirectToAction(nameof(Details), new { id });
    }

    private async Task<Query?> GetDepartmentQueryAsync(int id, ApplicationUser staff)
    {
        if (staff.DepartmentId == null)
        {
            return null;
        }

        return await _context.Queries.FirstOrDefaultAsync(q =>
            q.Id == id && q.DepartmentId == staff.DepartmentId);
    }
}