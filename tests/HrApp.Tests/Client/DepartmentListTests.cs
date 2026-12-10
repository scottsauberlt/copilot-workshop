using Bunit;
using HrApp.Client.Pages.Departments;
using HrApp.Shared;

namespace HrApp.Tests.Client;

public sealed class DepartmentListTests : ComponentTestBase
{
    [Fact]
    public void Lists_Departments_With_Links_To_Filtered_Employees()
    {
        var cut = Render<DepartmentList>();

        cut.WaitForAssertion(() => Assert.Equal(4, cut.FindAll("tbody tr").Count));
        Assert.NotNull(cut.Find("a[href='employees?departmentId=1']"));
    }

    [Fact]
    public void Deleting_A_Department_With_Employees_Shows_An_Error()
    {
        var cut = Render<DepartmentList>();
        cut.WaitForAssertion(() => Assert.Equal(4, cut.FindAll("tbody tr").Count));

        cut.FindAll("button.btn-outline-danger")[0].Click();

        cut.WaitForAssertion(() => Assert.Contains("Move or remove all employees", cut.Find(".alert-danger").TextContent));
        Assert.Equal(4, cut.FindAll("tbody tr").Count);
    }

    [Fact]
    public async Task Deleting_An_Empty_Department_Removes_It()
    {
        await DepartmentApi.CreateAsync(new DepartmentEditModel { Name = "Archive" });
        var cut = Render<DepartmentList>();
        cut.WaitForAssertion(() => Assert.Equal(5, cut.FindAll("tbody tr").Count));

        // Departments are sorted by name, so "Archive" is first.
        cut.FindAll("button.btn-outline-danger")[0].Click();

        cut.WaitForAssertion(() => Assert.Equal(4, cut.FindAll("tbody tr").Count));
    }

    [Fact]
    public void Delete_Does_Nothing_When_Cancelled()
    {
        JSInterop.Setup<bool>("confirm", _ => true).SetResult(false);
        var cut = Render<DepartmentList>();
        cut.WaitForAssertion(() => Assert.Equal(4, cut.FindAll("tbody tr").Count));

        cut.FindAll("button.btn-outline-danger")[0].Click();

        Assert.Empty(cut.FindAll(".alert-danger"));
    }
}
