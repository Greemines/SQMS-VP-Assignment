using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Sqms.Models;
using Sqms.ViewModels;

namespace Sqms.Controllers;

public partial class AdminController
{
    private static readonly string[] AssignableRoles = { "Staff", "Student", "Admin" };

    [HttpGet]
    public async Task<IActionResult> Users()
    {
        var users = await _context.Users
            .Include(u => u.Department)
            .OrderBy(u => u.FullName)
            .ToListAsync();

        var items = new List<UserListItemViewModel>();

        foreach (var user in users)
        {
            var roles = await _userManager.GetRolesAsync(user);

            items.Add(new UserListItemViewModel
            {
                Id = user.Id,
                FullName = user.FullName,
                Email = user.Email ?? string.Empty,
                Role = roles.FirstOrDefault() ?? "None",
                DepartmentName = user.Department?.Name,
                RegistrationNo = user.RegistrationNo,
                IsActive = user.IsActive
            });
        }

        return View(items);
    }

    [HttpGet]
    public async Task<IActionResult> CreateUser()
    {
        var model = new UserFormViewModel { Role = "Staff" };
        await LoadUserListsAsync(model);
        return View("UserForm", model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateUser(UserFormViewModel model)
    {
        var email = model.Email.Trim();

        if (!AssignableRoles.Contains(model.Role))
        {
            ModelState.AddModelError(nameof(model.Role), "Select a valid role");
        }

        if (string.IsNullOrWhiteSpace(model.Password))
        {
            ModelState.AddModelError(nameof(model.Password), "Password is required");
        }

        if (model.Role == "Staff")
        {
            var departmentExists = model.DepartmentId != null
                && await _context.Departments.AnyAsync(d => d.Id == model.DepartmentId);

            if (!departmentExists)
            {
                ModelState.AddModelError(nameof(model.DepartmentId), "Select a department for staff members");
            }
        }

        if (model.Role == "Student" && string.IsNullOrWhiteSpace(model.RegistrationNo))
        {
            ModelState.AddModelError(nameof(model.RegistrationNo), "Registration number is required for students");
        }

        if (await _userManager.FindByEmailAsync(email) != null)
        {
            ModelState.AddModelError(nameof(model.Email), "A user with this email already exists");
        }

        if (!ModelState.IsValid)
        {
            await LoadUserListsAsync(model);
            return View("UserForm", model);
        }

        var user = new ApplicationUser
        {
            UserName = email,
            Email = email,
            FullName = model.FullName.Trim(),
            RegistrationNo = model.Role == "Student" ? model.RegistrationNo!.Trim() : null,
            DepartmentId = model.Role == "Staff" ? model.DepartmentId : null,
            IsActive = model.IsActive,
            EmailConfirmed = true
        };

        var result = await _userManager.CreateAsync(user, model.Password!);

        if (!result.Succeeded)
        {
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }

            await LoadUserListsAsync(model);
            return View("UserForm", model);
        }

        await _userManager.AddToRoleAsync(user, model.Role);

        TempData["Success"] = "User created.";
        return RedirectToAction(nameof(Users));
    }

    [HttpGet]
    public async Task<IActionResult> EditUser(string id)
    {
        var user = await _userManager.FindByIdAsync(id);
        if (user == null)
        {
            return NotFound();
        }

        var roles = await _userManager.GetRolesAsync(user);

        var model = new UserFormViewModel
        {
            Id = user.Id,
            FullName = user.FullName,
            Email = user.Email ?? string.Empty,
            Role = roles.FirstOrDefault() ?? string.Empty,
            DepartmentId = user.DepartmentId,
            RegistrationNo = user.RegistrationNo,
            IsActive = user.IsActive
        };

        await LoadUserListsAsync(model);
        return View("UserForm", model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditUser(UserFormViewModel model)
    {
        var user = model.Id == null ? null : await _userManager.FindByIdAsync(model.Id);
        if (user == null)
        {
            return NotFound();
        }

        var roles = await _userManager.GetRolesAsync(user);
        var role = roles.FirstOrDefault() ?? string.Empty;
        model.Role = role;
        model.Email = user.Email ?? string.Empty;

        ModelState.Remove(nameof(model.Password));

        if (role == "Staff")
        {
            var departmentExists = model.DepartmentId != null
                && await _context.Departments.AnyAsync(d => d.Id == model.DepartmentId);

            if (!departmentExists)
            {
                ModelState.AddModelError(nameof(model.DepartmentId), "Select a department for staff members");
            }
        }

        if (role == "Student" && string.IsNullOrWhiteSpace(model.RegistrationNo))
        {
            ModelState.AddModelError(nameof(model.RegistrationNo), "Registration number is required for students");
        }

        if (!model.IsActive && user.Id == _userManager.GetUserId(User))
        {
            ModelState.AddModelError(nameof(model.IsActive), "You cannot deactivate your own account");
        }

        if (!ModelState.IsValid)
        {
            await LoadUserListsAsync(model);
            return View("UserForm", model);
        }

        user.FullName = model.FullName.Trim();
        user.RegistrationNo = role == "Student" ? model.RegistrationNo!.Trim() : null;
        user.DepartmentId = role == "Staff" ? model.DepartmentId : null;
        user.IsActive = model.IsActive;

        var result = await _userManager.UpdateAsync(user);

        if (!result.Succeeded)
        {
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }

            await LoadUserListsAsync(model);
            return View("UserForm", model);
        }

        TempData["Success"] = "User updated.";
        return RedirectToAction(nameof(Users));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleUserStatus(string id)
    {
        var user = await _userManager.FindByIdAsync(id);
        if (user == null)
        {
            return NotFound();
        }

        if (user.Id == _userManager.GetUserId(User))
        {
            TempData["Error"] = "You cannot deactivate your own account.";
            return RedirectToAction(nameof(Users));
        }

        user.IsActive = !user.IsActive;
        await _userManager.UpdateAsync(user);

        TempData["Success"] = user.IsActive ? "User activated." : "User deactivated.";
        return RedirectToAction(nameof(Users));
    }

    private async Task LoadUserListsAsync(UserFormViewModel model)
    {
        model.Departments = await _context.Departments
            .OrderBy(d => d.Name)
            .Select(d => new SelectListItem { Value = d.Id.ToString(), Text = d.Name })
            .ToListAsync();

        model.Roles = AssignableRoles
            .Select(r => new SelectListItem { Value = r, Text = r })
            .ToList();
    }
}