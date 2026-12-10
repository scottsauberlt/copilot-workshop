using HrApp.Data;
using HrApp.Shared;
using Microsoft.EntityFrameworkCore;

namespace HrApp.Endpoints;

public static class EmployeeEndpoints
{
    public static void MapEmployeeEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/employees").WithTags("Employees");

        group.MapGet("/", async (string? search, int? departmentId, HrDbContext db) =>
        {
            var query = db.Employees.AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var pattern = $"%{search.Trim()}%";
                query = query.Where(e =>
                    EF.Functions.Like(e.FirstName, pattern) ||
                    EF.Functions.Like(e.LastName, pattern) ||
                    EF.Functions.Like(e.Email, pattern) ||
                    EF.Functions.Like(e.JobTitle, pattern));
            }

            if (departmentId is not null)
            {
                query = query.Where(e => e.DepartmentId == departmentId);
            }

            return await query
                .OrderBy(e => e.LastName).ThenBy(e => e.FirstName)
                .Select(ToDto)
                .ToListAsync();
        });

        group.MapGet("/{id:int}", async (int id, HrDbContext db) =>
            await db.Employees.Where(e => e.Id == id).Select(ToDto).FirstOrDefaultAsync() is { } employee
                ? Results.Ok(employee)
                : Results.NotFound());

        group.MapPost("/", async (EmployeeEditModel model, HrDbContext db, ILogger<Program> logger) =>
        {
            if (await ValidateAsync(model, db, existingId: null) is { } problem)
            {
                return problem;
            }

            var employee = new Employee();
            Apply(model, employee);
            db.Employees.Add(employee);
            await db.SaveChangesAsync();

            Log.EmployeeCreated(logger, employee.Id);
            var created = await db.Employees.Where(e => e.Id == employee.Id).Select(ToDto).FirstAsync();
            return Results.Created($"/api/employees/{employee.Id}", created);
        });

        group.MapPut("/{id:int}", async (int id, EmployeeEditModel model, HrDbContext db, ILogger<Program> logger) =>
        {
            var employee = await db.Employees.FindAsync(id);
            if (employee is null)
            {
                return Results.NotFound();
            }

            if (await ValidateAsync(model, db, existingId: id) is { } problem)
            {
                return problem;
            }

            Apply(model, employee);
            await db.SaveChangesAsync();
            Log.EmployeeUpdated(logger, id);

            return Results.NoContent();
        });

        group.MapDelete("/{id:int}", async (int id, HrDbContext db, ILogger<Program> logger) =>
        {
            var employee = await db.Employees.FindAsync(id);
            if (employee is null)
            {
                return Results.NotFound();
            }

            db.Employees.Remove(employee);
            await db.SaveChangesAsync();
            Log.EmployeeDeleted(logger, id);

            return Results.NoContent();
        });
    }

    private static readonly System.Linq.Expressions.Expression<Func<Employee, EmployeeDto>> ToDto = e =>
        new EmployeeDto(e.Id, e.FirstName, e.LastName, e.Email, e.JobTitle,
            e.DepartmentId, e.Department.Name, e.HireDate, e.Salary, e.IsActive);

    private static void Apply(EmployeeEditModel model, Employee employee)
    {
        employee.FirstName = model.FirstName.Trim();
        employee.LastName = model.LastName.Trim();
        employee.Email = model.Email.Trim().ToLowerInvariant();
        employee.JobTitle = model.JobTitle.Trim();
        employee.DepartmentId = model.DepartmentId;
        employee.HireDate = model.HireDate;
        employee.Salary = model.Salary;
        employee.IsActive = model.IsActive;
    }

    private static async Task<IResult?> ValidateAsync(EmployeeEditModel model, HrDbContext db, int? existingId)
    {
        if (ValidationHelper.Validate(model) is { } problem)
        {
            return problem;
        }

        var errors = new Dictionary<string, string[]>();

        var email = model.Email.Trim().ToLowerInvariant();
        if (await db.Employees.AnyAsync(e => e.Email == email && e.Id != existingId))
        {
            errors[nameof(EmployeeEditModel.Email)] = ["An employee with this email already exists."];
        }

        if (!await db.Departments.AnyAsync(d => d.Id == model.DepartmentId))
        {
            errors[nameof(EmployeeEditModel.DepartmentId)] = ["The selected department does not exist."];
        }

        return errors.Count > 0 ? Results.ValidationProblem(errors) : null;
    }
}
