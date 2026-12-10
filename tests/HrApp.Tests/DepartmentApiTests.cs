using System.Net;
using System.Net.Http.Json;
using HrApp.Shared;

namespace HrApp.Tests;

public class DepartmentApiTests : IDisposable
{
    private readonly HrAppFactory factory = new();
    private readonly HttpClient client;

    public DepartmentApiTests() => client = factory.CreateClient();

    public void Dispose() => factory.Dispose();

    [Fact]
    public async Task GetAll_ReturnsSeededDepartmentsWithEmployeeCounts()
    {
        var departments = await client.GetFromJsonAsync<List<DepartmentDto>>("/api/departments");

        Assert.NotNull(departments);
        var engineering = Assert.Single(departments, d => d.Name == "Engineering");
        Assert.Equal(3, engineering.EmployeeCount);
    }

    [Fact]
    public async Task Create_Update_Delete_RoundTrips()
    {
        var create = await client.PostAsJsonAsync("/api/departments", new DepartmentEditModel { Name = "Marketing" });
        Assert.Equal(HttpStatusCode.Created, create.StatusCode);
        var created = await create.Content.ReadFromJsonAsync<DepartmentDto>();

        var update = await client.PutAsJsonAsync($"/api/departments/{created!.Id}",
            new DepartmentEditModel { Name = "Brand Marketing", Description = "Brand and campaigns" });
        Assert.Equal(HttpStatusCode.NoContent, update.StatusCode);

        var updated = await client.GetFromJsonAsync<DepartmentDto>($"/api/departments/{created.Id}");
        Assert.Equal("Brand Marketing", updated!.Name);

        var delete = await client.DeleteAsync($"/api/departments/{created.Id}");
        Assert.Equal(HttpStatusCode.NoContent, delete.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await client.GetAsync($"/api/departments/{created.Id}")).StatusCode);
    }

    [Fact]
    public async Task Create_WithDuplicateName_ReturnsValidationProblem()
    {
        var response = await client.PostAsJsonAsync("/api/departments", new DepartmentEditModel { Name = "Engineering" });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Contains("already exists", await response.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task Delete_DepartmentWithEmployees_ReturnsConflict()
    {
        var departments = await client.GetFromJsonAsync<List<DepartmentDto>>("/api/departments");
        var engineering = departments!.Single(d => d.Name == "Engineering");

        var response = await client.DeleteAsync($"/api/departments/{engineering.Id}");

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }
}
