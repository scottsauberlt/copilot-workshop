using System.Net;
using System.Net.Http.Json;
using HrApp.Shared;

namespace HrApp.Tests;

public class EmployeeApiTests : IDisposable
{
    private readonly HrAppFactory factory = new();
    private readonly HttpClient client;

    public EmployeeApiTests() => client = factory.CreateClient();

    public void Dispose() => factory.Dispose();

    private async Task<int> GetDepartmentIdAsync(string name)
    {
        var departments = await client.GetFromJsonAsync<List<DepartmentDto>>("/api/departments");
        return departments!.Single(d => d.Name == name).Id;
    }

    private static EmployeeEditModel NewEmployee(int departmentId, string email = "new.hire@contoso.com") => new()
    {
        FirstName = "New",
        LastName = "Hire",
        Email = email,
        JobTitle = "Analyst",
        DepartmentId = departmentId,
        HireDate = new DateOnly(2026, 1, 5),
        Salary = 70_000m
    };

    [Fact]
    public async Task GetAll_FiltersBySearchTerm_CaseInsensitive()
    {
        var employees = await client.GetFromJsonAsync<List<EmployeeDto>>("/api/employees?search=LOVELACE");

        var employee = Assert.Single(employees!);
        Assert.Equal("Ada Lovelace", employee.FullName);
    }

    [Fact]
    public async Task GetAll_FiltersByDepartment()
    {
        var hrId = await GetDepartmentIdAsync("Human Resources");

        var employees = await client.GetFromJsonAsync<List<EmployeeDto>>($"/api/employees?departmentId={hrId}");

        Assert.Equal(2, employees!.Count);
        Assert.All(employees, e => Assert.Equal("Human Resources", e.DepartmentName));
    }

    [Fact]
    public async Task Create_Update_Delete_RoundTrips()
    {
        var financeId = await GetDepartmentIdAsync("Finance");

        var create = await client.PostAsJsonAsync("/api/employees", NewEmployee(financeId));
        Assert.Equal(HttpStatusCode.Created, create.StatusCode);
        var created = await create.Content.ReadFromJsonAsync<EmployeeDto>();
        Assert.Equal("Finance", created!.DepartmentName);

        var changes = NewEmployee(financeId);
        changes.JobTitle = "Senior Analyst";
        changes.IsActive = false;
        var update = await client.PutAsJsonAsync($"/api/employees/{created.Id}", changes);
        Assert.Equal(HttpStatusCode.NoContent, update.StatusCode);

        var updated = await client.GetFromJsonAsync<EmployeeDto>($"/api/employees/{created.Id}");
        Assert.Equal("Senior Analyst", updated!.JobTitle);
        Assert.False(updated.IsActive);

        var delete = await client.DeleteAsync($"/api/employees/{created.Id}");
        Assert.Equal(HttpStatusCode.NoContent, delete.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await client.GetAsync($"/api/employees/{created.Id}")).StatusCode);
    }

    [Fact]
    public async Task Create_WithDuplicateEmail_ReturnsValidationProblem()
    {
        var financeId = await GetDepartmentIdAsync("Finance");

        var response = await client.PostAsJsonAsync("/api/employees", NewEmployee(financeId, "ADA.LOVELACE@contoso.com"));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Contains("email already exists", await response.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task Create_WithMissingFields_ReturnsValidationProblem()
    {
        var response = await client.PostAsJsonAsync("/api/employees", new EmployeeEditModel());

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var body = await response.Content.ReadAsStringAsync();
        Assert.Contains("FirstName", body);
        Assert.Contains("DepartmentId", body);
    }

    [Fact]
    public async Task Dashboard_ReturnsCountsAndMostRecentHiresFirst()
    {
        var summary = await client.GetFromJsonAsync<DashboardSummary>("/api/dashboard");

        Assert.Equal(8, summary!.TotalEmployees);
        Assert.Equal(7, summary.ActiveEmployees);
        Assert.Equal(4, summary.DepartmentCount);
        Assert.Equal("Warren Buffett", summary.RecentHires[0].FullName);
    }
}
