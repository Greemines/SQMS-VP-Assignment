using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Sqms.Models;
using Sqms.ViewModels;

namespace Sqms.Controllers;

public partial class AdminController
{
    [HttpGet]
    public async Task<IActionResult> Categories()
    {
        var items = await _context.QueryCategories
            .OrderBy(c => c.Name)
            .Select(c => new CategoryListItemViewModel
            {
                Id = c.Id,
                Name = c.Name,
                QueryCount = c.Queries.Count
            })
            .ToListAsync();

        return View(items);
    }

    [HttpGet]
    public IActionResult CreateCategory()
    {
        return View("CategoryForm", new CategoryFormViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateCategory(CategoryFormViewModel model)
    {
        var name = model.Name.Trim();

        if (await _context.QueryCategories.AnyAsync(c => c.Name == name))
        {
            ModelState.AddModelError(nameof(model.Name), "A category with this name already exists");
        }

        if (!ModelState.IsValid)
        {
            return View("CategoryForm", model);
        }

        _context.QueryCategories.Add(new QueryCategory { Name = name });
        await _context.SaveChangesAsync();

        TempData["Success"] = "Category added.";
        return RedirectToAction(nameof(Categories));
    }

    [HttpGet]
    public async Task<IActionResult> EditCategory(int id)
    {
        var category = await _context.QueryCategories.FindAsync(id);
        if (category == null)
        {
            return NotFound();
        }

        return View("CategoryForm", new CategoryFormViewModel { Id = category.Id, Name = category.Name });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditCategory(CategoryFormViewModel model)
    {
        var category = await _context.QueryCategories.FindAsync(model.Id);
        if (category == null)
        {
            return NotFound();
        }

        var name = model.Name.Trim();

        if (await _context.QueryCategories.AnyAsync(c => c.Name == name && c.Id != model.Id))
        {
            ModelState.AddModelError(nameof(model.Name), "A category with this name already exists");
        }

        if (!ModelState.IsValid)
        {
            return View("CategoryForm", model);
        }

        category.Name = name;
        await _context.SaveChangesAsync();

        TempData["Success"] = "Category updated.";
        return RedirectToAction(nameof(Categories));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteCategory(int id)
    {
        var category = await _context.QueryCategories.FindAsync(id);
        if (category == null)
        {
            return NotFound();
        }

        if (await _context.Queries.AnyAsync(q => q.CategoryId == id))
        {
            TempData["Error"] = "This category cannot be deleted because queries are linked to it.";
            return RedirectToAction(nameof(Categories));
        }

        _context.QueryCategories.Remove(category);
        await _context.SaveChangesAsync();

        TempData["Success"] = "Category deleted.";
        return RedirectToAction(nameof(Categories));
    }
}