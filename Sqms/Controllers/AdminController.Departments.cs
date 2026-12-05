using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Sqms.Models;
using Sqms.ViewModels;

namespace Sqms.Controllers;

public partial class AdminController
{
    [HttpGet]
    public async Task<IActionResult> Departments()
    {
        var items = await _context.Departments
            .OrderBy(d => d.Name)
            .Select(d => new DepartmentListItemViewModel
            {
                Id = d.Id,
                Name = d.Name,
                Description = d.Description,
                StaffCount = d.StaffMembers.Count,
                QueryCount = d.Queries.Count
            })
            .ToListAsync();

        return View(items);
    }

    [HttpGet]
    public IActionResult CreateDepartment()
    {
        return View("DepartmentForm", new DepartmentFormViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateDepartment(DepartmentFormViewModel model)
    {
        var name = model.Name.Trim();

        if (await _context.Departments.AnyAsync(d => d.Name == name))
        {
            ModelState.AddModelError(nameof(model.Name), "A department with this name already exists");
        }

        if (!ModelState.IsValid)
        {
            return View("DepartmentForm", model);
        }

        _context.Departments.Add(new Department
        {
            Name = name,
            Description = string.IsNullOrWhiteSpace(model.Description) ? null : model.Description.Trim()
        });
        await _context.SaveChangesAsync();

        TempData["Success"] = "Department added.";
        return RedirectToAction(nameof(Departments));
    }

    [HttpGet]
    public async Task<IActionResult> EditDepartment(int id)
    {
        var department = await _context.Departments.FindAsync(id);
        if (department == null)
        {
            return NotFound();
        }

        return View("DepartmentForm", new DepartmentFormViewModel
        {
            Id = department.Id,
            Name = department.Name,
            Description = department.Description
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditDepartment(DepartmentFormViewModel model)
    {
        var department = await _context.Departments.FindAsync(model.Id);
        if (department == null)
        {
            return NotFound();
        }

        var name = model.Name.Trim();

        if (await _context.Departments.AnyAsync(d => d.Name == name && d.Id != model.Id))
        {
            ModelState.AddModelError(nameof(model.Name), "A department with this name already exists");
        }

        if (!ModelState.IsValid)
        {
            return View("DepartmentForm", model);
        }

        department.Name = name;
        department.Description = string.IsNullOrWhiteSpace(model.Description) ? null : model.Description.Trim();
        await _context.SaveChangesAsync();

        TempData["Success"] = "Department updated.";
        return RedirectToAction(nameof(Departments));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteDepartment(int id)
    {
        var department = await _context.Departments.FindAsync(id);
        if (department == null)
        {
            return NotFound();
        }

        var inUse = await _context.Users.AnyAsync(u => u.DepartmentId == id)
            || await _context.Queries.AnyAsync(q => q.DepartmentId == id);

        if (inUse)
        {
            TempData["Error"] = "This department cannot be deleted because staff or queries are linked to it.";
            return RedirectToAction(nameof(Departments));
        }

        _context.Departments.Remove(department);
        await _context.SaveChangesAsync();

        TempData["Success"] = "Department deleted.";
        return RedirectToAction(nameof(Departments));
    }
}