using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Sqms.Models;

namespace Sqms.Data;

public static class DbSeeder
{
    public static readonly string[] Roles = { "Admin", "Staff", "Student" };

    public static async Task SeedAsync(IServiceProvider services)
    {
        var context = services.GetRequiredService<ApplicationDbContext>();
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
        var configuration = services.GetRequiredService<IConfiguration>();

        await context.Database.MigrateAsync();

        foreach (var role in Roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new IdentityRole(role));
            }
        }

        if (!await context.Departments.AnyAsync())
        {
            context.Departments.AddRange(
                new Department { Name = "Admissions", Description = "Admission related queries" },
                new Department { Name = "Finance", Description = "Fee and payment queries" },
                new Department { Name = "Examination", Description = "Exams and results queries" },
                new Department { Name = "Hostel", Description = "Hostel and accommodation queries" },
                new Department { Name = "Timetable", Description = "Class schedule queries" });
            await context.SaveChangesAsync();
        }

        if (!await context.QueryCategories.AnyAsync())
        {
            context.QueryCategories.AddRange(
                new QueryCategory { Name = "Admissions" },
                new QueryCategory { Name = "Fees" },
                new QueryCategory { Name = "Exams" },
                new QueryCategory { Name = "Results" },
                new QueryCategory { Name = "Hostel" },
                new QueryCategory { Name = "Timetable" });
            await context.SaveChangesAsync();
        }

        var adminEmail = configuration["SeedAdmin:Email"];
        var adminPassword = configuration["SeedAdmin:Password"];
        var adminName = configuration["SeedAdmin:FullName"] ?? "Administrator";

        if (string.IsNullOrWhiteSpace(adminEmail) || string.IsNullOrWhiteSpace(adminPassword))
        {
            return;
        }

        var existingAdmin = await userManager.FindByEmailAsync(adminEmail);
        if (existingAdmin == null)
        {
            var admin = new ApplicationUser
            {
                UserName = adminEmail,
                Email = adminEmail,
                FullName = adminName,
                EmailConfirmed = true,
                IsActive = true
            };

            var result = await userManager.CreateAsync(admin, adminPassword);
            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(admin, "Admin");
            }
        }
    }
}