using HrApp.Data;
using HrApp.Shared;
using Microsoft.EntityFrameworkCore;

namespace HrApp.Endpoints;

public static class DepartmentEndpoints
{
    public static void MapDepartmentEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/departments").WithTags("Departments");

        group.MapGet("/", async (HrDbContext db) =>
            await db.Departments
                .OrderBy(d => d.Name)
                .Select(d => new DepartmentDto(d.Id, d.Name, d.Description, d.Employees.Count))
                .ToListAsync());

        group.MapGet("/{id:int}", async (int id, HrDbContext db) =>
            await db.Departments
                .Where(d => d.Id == id)
                .Select(d => new DepartmentDto(d.Id, d.Name, d.Description, d.Employees.Count))
                .FirstOrDefaultAsync() is { } department
                ? Results.Ok(department)
                : Results.NotFound());

        group.MapPost("/", async (DepartmentEditModel model, HrDbContext db, ILogger<Program> logger) =>
        {
            if (await ValidateAsync(model, db, existingId: null) is { } problem)
            {
                return problem;
            }

            var department = new Department { Name = model.Name.Trim(), Description = model.Description };
            db.Departments.Add(department);
            await db.SaveChangesAsync();
            Log.DepartmentCreated(logger, department.Id);

            return Results.Created($"/api/departments/{department.Id}",
                new DepartmentDto(department.Id, department.Name, department.Description, 0));
        });

        group.MapPut("/{id:int}", async (int id, DepartmentEditModel model, HrDbContext db, ILogger<Program> logger) =>
        {
            var department = await db.Departments.FindAsync(id);
            if (department is null)
            {
                return Results.NotFound();
            }

            if (await ValidateAsync(model, db, existingId: id) is { } problem)
            {
                return problem;
            }

            department.Name = model.Name.Trim();
            department.Description = model.Description;
            await db.SaveChangesAsync();
            Log.DepartmentUpdated(logger, id);

            return Results.NoContent();
        });

        group.MapDelete("/{id:int}", async (int id, HrDbContext db, ILogger<Program> logger) =>
        {
            var department = await db.Departments.FindAsync(id);
            if (department is null)
            {
                return Results.NotFound();
            }

            if (await db.Employees.AnyAsync(e => e.DepartmentId == id))
            {
                Log.DepartmentDeleteBlocked(logger, id);
                return Results.Problem(
                    statusCode: StatusCodes.Status409Conflict,
                    title: "Department has employees",
                    detail: "Move or remove all employees from this department before deleting it.");
            }

            db.Departments.Remove(department);
            await db.SaveChangesAsync();
            Log.DepartmentDeleted(logger, id);

            return Results.NoContent();
        });
    }

    private static async Task<IResult?> ValidateAsync(DepartmentEditModel model, HrDbContext db, int? existingId)
    {
        if (ValidationHelper.Validate(model) is { } problem)
        {
            return problem;
        }

        var name = model.Name.Trim();
        if (await db.Departments.AnyAsync(d => d.Name == name && d.Id != existingId))
        {
            return Results.ValidationProblem(new Dictionary<string, string[]>
            {
                [nameof(DepartmentEditModel.Name)] = ["A department with this name already exists."]
            });
        }

        return null;
    }
}
