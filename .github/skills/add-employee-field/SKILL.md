---
name: add-employee-field
description: Add a new field to employees end to end (entity, DTOs, API, Blazor pages, seed data, and tests). Use when asked to add or change an employee property such as phone number or office location.
---

# Add an employee field end to end

1. **Entity**: add the property to `src/HrApp/Data/Employee.cs`. Configure length and other constraints in `HrDbContext.OnModelCreating` if needed.
2. **Shared models**: in `src/HrApp.Shared/EmployeeModels.cs`:
   - Add it to `EmployeeDto`.
   - Add it to `EmployeeEditModel` with DataAnnotations.
3. **API**: in `src/HrApp/Endpoints/EmployeeEndpoints.cs`:
   - Map the field in the `ToDto` projection.
   - Set it in the create and update handlers.
   - Add server-side checks there if needed, returning `ValidationProblem`.
4. **Seed data**: give the sample employees values in `src/HrApp/Data/SeedData.cs`.
5. **UI**:
   - Add an input with an `id`, a label, and a `ValidationMessage` to `Pages/Employees/EmployeeForm.razor`, and map it in the edit model.
   - Show it in `EmployeeDetails.razor`, and in `EmployeeList.razor` if useful.
6. **Tests**:
   - Extend `tests/HrApp.Tests/Api/EmployeeApiTests.cs` to cover saving and validation.
   - Extend `tests/HrApp.Tests/Client/EmployeeFormTests.cs` so the field round-trips through the form.
7. Delete your local `hrapp.db`, because the schema comes from `EnsureCreated`. Then run `dotnet build`, `dotnet test`, and `dotnet format --verify-no-changes`.
