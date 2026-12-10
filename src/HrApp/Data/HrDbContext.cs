using Microsoft.EntityFrameworkCore;

namespace HrApp.Data;

public class HrDbContext(DbContextOptions<HrDbContext> options) : DbContext(options)
{
    public DbSet<Employee> Employees => Set<Employee>();
    public DbSet<Department> Departments => Set<Department>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Department>(department =>
        {
            department.Property(d => d.Name).HasMaxLength(100).IsRequired();
            department.Property(d => d.Description).HasMaxLength(500);
            department.HasIndex(d => d.Name).IsUnique();
        });

        modelBuilder.Entity<Employee>(employee =>
        {
            employee.Property(e => e.FirstName).HasMaxLength(50).IsRequired();
            employee.Property(e => e.LastName).HasMaxLength(50).IsRequired();
            employee.Property(e => e.Email).HasMaxLength(200).IsRequired();
            employee.Property(e => e.JobTitle).HasMaxLength(100).IsRequired();
            employee.HasIndex(e => e.Email).IsUnique();

            // Prevent deleting a department that still has employees.
            employee.HasOne(e => e.Department)
                .WithMany(d => d.Employees)
                .HasForeignKey(e => e.DepartmentId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
