using Bunit;
using HrApp.Client.Pages.Employees;

namespace HrApp.Tests.Client;

public sealed class EmployeeDetailsTests : ComponentTestBase
{
    [Fact]
    public void Shows_Employee_Details()
    {
        var cut = Render<EmployeeDetails>(p => p.Add(c => c.Id, 7));

        cut.WaitForAssertion(() => Assert.Equal("Mary Kay", cut.Find("h1").TextContent));
        Assert.Contains("Sales Manager", cut.Markup);
        Assert.Contains("Inactive", cut.Markup);
    }

    [Fact]
    public void Shows_Not_Found_For_Unknown_Employee()
    {
        var cut = Render<EmployeeDetails>(p => p.Add(c => c.Id, 999));

        cut.WaitForAssertion(() => Assert.Contains("Employee not found.", cut.Markup));
    }
}
