using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Sqms.Models;

namespace Sqms.Data;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Department> Departments => Set<Department>();
    public DbSet<QueryCategory> QueryCategories => Set<QueryCategory>();
    public DbSet<Query> Queries => Set<Query>();
    public DbSet<QueryResponse> QueryResponses => Set<QueryResponse>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<ApplicationUser>().ToTable("Users");

        builder.Entity<ApplicationUser>()
            .HasOne(u => u.Department)
            .WithMany(d => d.StaffMembers)
            .HasForeignKey(u => u.DepartmentId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Query>()
            .HasOne(q => q.Student)
            .WithMany()
            .HasForeignKey(q => q.StudentId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Query>()
            .HasOne(q => q.Category)
            .WithMany(c => c.Queries)
            .HasForeignKey(q => q.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Query>()
            .HasOne(q => q.Department)
            .WithMany(d => d.Queries)
            .HasForeignKey(q => q.DepartmentId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Query>()
            .HasOne(q => q.AssignedStaff)
            .WithMany()
            .HasForeignKey(q => q.AssignedStaffId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<QueryResponse>()
            .HasOne(r => r.Query)
            .WithMany(q => q.Responses)
            .HasForeignKey(r => r.QueryId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Entity<QueryResponse>()
            .HasOne(r => r.Responder)
            .WithMany()
            .HasForeignKey(r => r.ResponderId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Query>()
            .Property(q => q.Status)
            .HasConversion<string>()
            .HasMaxLength(20);

        builder.Entity<Query>()
            .Property(q => q.Priority)
            .HasConversion<string>()
            .HasMaxLength(20);
    }
}