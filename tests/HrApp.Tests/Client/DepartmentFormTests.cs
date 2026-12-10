using Bunit;
using HrApp.Client.Pages.Departments;

namespace HrApp.Tests.Client;

public sealed class DepartmentFormTests : ComponentTestBase
{
    [Fact]
    public async Task Creating_A_Department_Saves_And_Returns_To_List()
    {
        var cut = Render<DepartmentForm>();

        cut.Find("#name").Change("Legal");
        cut.Find("#description").Change("Contracts and compliance.");
        cut.Find("form").Submit();

        cut.WaitForAssertion(() => Assert.EndsWith("/departments", Navigation.Uri, StringComparison.Ordinal));
        Assert.Contains(await DepartmentApi.GetAllAsync(), d => d.Name == "Legal");
    }

    [Fact]
    public void Submitting_Without_A_Name_Shows_Validation_Error()
    {
        var cut = Render<DepartmentForm>();

        cut.Find("form").Submit();

        Assert.NotEmpty(cut.FindAll(".validation-message"));
    }

    [Fact]
    public void Duplicate_Name_Shows_Server_Error()
    {
        var cut = Render<DepartmentForm>();

        cut.Find("#name").Change("Sales");
        cut.Find("form").Submit();

        cut.WaitForAssertion(() => Assert.Contains("already exists", cut.Find(".alert-danger").TextContent));
    }

    [Fact]
    public async Task Editing_A_Department_Saves_Changes()
    {
        var cut = Render<DepartmentForm>(p => p.Add(c => c.Id, 4));
        cut.WaitForAssertion(() => Assert.Equal("Finance", cut.Find("#name").GetAttribute("value")));

        cut.Find("#name").Change("Finance & Accounting");
        cut.Find("form").Submit();

        cut.WaitForAssertion(() => Assert.EndsWith("/departments", Navigation.Uri, StringComparison.Ordinal));
        Assert.Equal("Finance & Accounting", (await DepartmentApi.GetAsync(4))!.Name);
    }

    [Fact]
    public void Editing_An_Unknown_Department_Returns_To_List()
    {
        var cut = Render<DepartmentForm>(p => p.Add(c => c.Id, 999));

        cut.WaitForAssertion(() => Assert.EndsWith("/departments", Navigation.Uri, StringComparison.Ordinal));
    }
}
