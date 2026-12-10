using HrApp.Data;
using HrApp.Shared;
using Microsoft.EntityFrameworkCore;

namespace HrApp.Endpoints;

public static class DashboardEndpoints
{
    public static void MapDashboardEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet("/dashboard", async (HrDbContext db) =>
        {
            var recentHires = await db.Employees
                .OrderByDescending(e => e.HireDate)
                .Take(5)
                .Select(e => new EmployeeDto(e.Id, e.FirstName, e.LastName, e.Email, e.JobTitle,
                    e.DepartmentId, e.Department.Name, e.HireDate, e.Salary, e.IsActive))
                .ToListAsync();

            return new DashboardSummary(
                TotalEmployees: await db.Employees.CountAsync(),
                ActiveEmployees: await db.Employees.CountAsync(e => e.IsActive),
                DepartmentCount: await db.Departments.CountAsync(),
                RecentHires: recentHires);
        }).WithTags("Dashboard");
    }
}
