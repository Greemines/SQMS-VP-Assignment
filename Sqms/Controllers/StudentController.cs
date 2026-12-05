using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Sqms.Data;
using Sqms.Models;
using Sqms.ViewModels;

namespace Sqms.Controllers;

[Authorize(Roles = "Student")]
public class StudentController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public StudentController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    public async Task<IActionResult> Index()
    {
        var studentId = _userManager.GetUserId(User);

        var queries = await _context.Queries
            .Where(q => q.StudentId == studentId)
            .OrderByDescending(q => q.CreatedOn)
            .Select(q => new StudentQueryListItemViewModel
            {
                Id = q.Id,
                Title = q.Title,
                CategoryName = q.Category!.Name,
                DepartmentName = q.Department != null ? q.Department.Name : null,
                Status = q.Status,
                Priority = q.Priority,
                CreatedOn = q.CreatedOn
            })
            .ToListAsync();

        return View(queries);
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var model = new CreateQueryViewModel();
        await LoadCategoriesAsync(model);
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateQueryViewModel model)
    {
        var categoryExists = await _context.QueryCategories.AnyAsync(c => c.Id == model.CategoryId);
        if (!categoryExists)
        {
            ModelState.AddModelError(nameof(model.CategoryId), "Please select a valid category");
        }

        if (!ModelState.IsValid)
        {
            await LoadCategoriesAsync(model);
            return View(model);
        }

        var query = new Query
        {
            Title = model.Title.Trim(),
            Description = model.Description.Trim(),
            CategoryId = model.CategoryId,
            Priority = model.Priority,
            Status = QueryStatus.Submitted,
            StudentId = _userManager.GetUserId(User)!,
            CreatedOn = DateTime.UtcNow
        };

        _context.Queries.Add(query);
        await _context.SaveChangesAsync();

        TempData["Success"] = "Your query has been submitted.";
        return RedirectToAction(nameof(Index));
    }
    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var model = await BuildDetailsAsync(id);
        if (model == null)
        {
            return NotFound();
        }

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddReply(AddReplyViewModel model)
    {
        var query = await GetOwnedQueryAsync(model.QueryId);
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

        var response = new QueryResponse
        {
            QueryId = query.Id,
            ResponderId = _userManager.GetUserId(User)!,
            Message = model.Message.Trim(),
            IsInternalNote = false,
            CreatedOn = DateTime.UtcNow
        };

        _context.QueryResponses.Add(response);
        await _context.SaveChangesAsync();

        TempData["Success"] = "Your message has been added.";
        return RedirectToAction(nameof(Details), new { id = query.Id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Reopen(int id)
    {
        var query = await GetOwnedQueryAsync(id);
        if (query == null)
        {
            return NotFound();
        }

        if (query.Status != QueryStatus.Resolved)
        {
            TempData["Error"] = "Only a resolved query can be reopened.";
            return RedirectToAction(nameof(Details), new { id });
        }

        if (query.ReopenCount >= 1)
        {
            TempData["Error"] = "This query has already been reopened once.";
            return RedirectToAction(nameof(Details), new { id });
        }

        query.ReopenCount += 1;
        query.Status = query.DepartmentId != null ? QueryStatus.Assigned : QueryStatus.Submitted;
        await _context.SaveChangesAsync();

        TempData["Success"] = "The query has been reopened.";
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Close(int id)
    {
        var query = await GetOwnedQueryAsync(id);
        if (query == null)
        {
            return NotFound();
        }

        if (query.Status != QueryStatus.Resolved)
        {
            TempData["Error"] = "Only a resolved query can be closed.";
            return RedirectToAction(nameof(Details), new { id });
        }

        query.Status = QueryStatus.Closed;
        await _context.SaveChangesAsync();

        TempData["Success"] = "The query has been closed.";
        return RedirectToAction(nameof(Details), new { id });
    }
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var query = await GetOwnedQueryAsync(id);
        if (query == null)
        {
            return NotFound();
        }

        if (query.Status != QueryStatus.Submitted)
        {
            TempData["Error"] = "You can edit a query only while its status is Submitted.";
            return RedirectToAction(nameof(Details), new { id });
        }

        var model = new EditQueryViewModel
        {
            Id = query.Id,
            Title = query.Title,
            Description = query.Description,
            CategoryId = query.CategoryId,
            Priority = query.Priority
        };

        await LoadCategoriesAsync(model);
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(EditQueryViewModel model)
    {
        var query = await GetOwnedQueryAsync(model.Id);
        if (query == null)
        {
            return NotFound();
        }

        if (query.Status != QueryStatus.Submitted)
        {
            TempData["Error"] = "You can edit a query only while its status is Submitted.";
            return RedirectToAction(nameof(Details), new { id = model.Id });
        }

        var categoryExists = await _context.QueryCategories.AnyAsync(c => c.Id == model.CategoryId);
        if (!categoryExists)
        {
            ModelState.AddModelError(nameof(model.CategoryId), "Please select a valid category");
        }

        if (!ModelState.IsValid)
        {
            await LoadCategoriesAsync(model);
            return View(model);
        }

        query.Title = model.Title.Trim();
        query.Description = model.Description.Trim();
        query.CategoryId = model.CategoryId;
        query.Priority = model.Priority;
        await _context.SaveChangesAsync();

        TempData["Success"] = "Your query has been updated.";
        return RedirectToAction(nameof(Details), new { id = model.Id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var query = await GetOwnedQueryAsync(id);
        if (query == null)
        {
            return NotFound();
        }

        if (query.Status != QueryStatus.Submitted)
        {
            TempData["Error"] = "You can delete a query only while its status is Submitted.";
            return RedirectToAction(nameof(Details), new { id });
        }

        _context.Queries.Remove(query);
        await _context.SaveChangesAsync();

        TempData["Success"] = "The query has been deleted.";
        return RedirectToAction(nameof(Index));
    }

    private async Task<Query?> GetOwnedQueryAsync(int id)
    {
        var studentId = _userManager.GetUserId(User);
        return await _context.Queries.FirstOrDefaultAsync(q => q.Id == id && q.StudentId == studentId);
    }

    private async Task<QueryDetailsViewModel?> BuildDetailsAsync(int id)
    {
        var studentId = _userManager.GetUserId(User);

        return await _context.Queries
            .Where(q => q.Id == id && q.StudentId == studentId)
            .Select(q => new QueryDetailsViewModel
            {
                Id = q.Id,
                Title = q.Title,
                Description = q.Description,
                CategoryName = q.Category!.Name,
                DepartmentName = q.Department != null ? q.Department.Name : null,
                AssignedStaffName = q.AssignedStaff != null ? q.AssignedStaff.FullName : null,
                Status = q.Status,
                Priority = q.Priority,
                CreatedOn = q.CreatedOn,
                ReopenCount = q.ReopenCount,
                NewReply = new AddReplyViewModel { QueryId = q.Id },
                Responses = q.Responses
                    .Where(r => !r.IsInternalNote)
                    .OrderBy(r => r.CreatedOn)
                    .Select(r => new QueryResponseItemViewModel
                    {
                        ResponderName = r.Responder!.FullName,
                        IsFromStudent = r.ResponderId == studentId,
                        Message = r.Message,
                        CreatedOn = r.CreatedOn
                    })
                    .ToList()
            })
            .FirstOrDefaultAsync();
    }
    private async Task LoadCategoriesAsync(CreateQueryViewModel model)
    {
        model.Categories = await _context.QueryCategories
            .OrderBy(c => c.Name)
            .Select(c => new SelectListItem { Value = c.Id.ToString(), Text = c.Name })
            .ToListAsync();
    }
}