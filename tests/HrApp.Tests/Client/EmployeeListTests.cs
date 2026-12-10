using Bunit;
using HrApp.Client.Pages.Employees;

namespace HrApp.Tests.Client;

public sealed class EmployeeListTests : ComponentTestBase
{
    [Fact]
    public void Lists_All_Employees()
    {
        var cut = Render<EmployeeList>();

        cut.WaitForAssertion(() => Assert.Equal(8, cut.FindAll("tbody tr").Count));
        Assert.Contains("Inactive", cut.Markup);
    }

    [Fact]
    public void Search_Filters_The_List()
    {
        var cut = Render<EmployeeList>();
        cut.WaitForAssertion(() => Assert.Equal(8, cut.FindAll("tbody tr").Count));

        cut.Find("input").Input("lovelace");

        cut.WaitForAssertion(() => Assert.Single(cut.FindAll("tbody tr")));
        Assert.Contains("Ada Lovelace", cut.Find("tbody").TextContent);
    }

    [Fact]
    public void Search_With_No_Matches_Shows_Empty_Message()
    {
        var cut = Render<EmployeeList>();
        cut.WaitForAssertion(() => Assert.Equal(8, cut.FindAll("tbody tr").Count));

        cut.Find("input").Input("nobody-matches-this");

        cut.WaitForAssertion(() => Assert.Contains("No employees found.", cut.Markup));
    }

    [Fact]
    public void Department_Filter_From_Query_String_Is_Applied()
    {
        Navigation.NavigateTo("employees?departmentId=2");

        var cut = Render<EmployeeList>();

        cut.WaitForAssertion(() => Assert.Equal(2, cut.FindAll("tbody tr").Count));
        Assert.Equal("2", cut.Find("select").GetAttribute("value"));
    }

    [Fact]
    public void Selecting_A_Department_Filters_The_List()
    {
        var cut = Render<EmployeeList>();
        cut.WaitForAssertion(() => Assert.Equal(8, cut.FindAll("tbody tr").Count));

        cut.Find("select").Change("1");

        cut.WaitForAssertion(() => Assert.Equal(3, cut.FindAll("tbody tr").Count));
    }

    [Fact]
    public void Delete_Removes_Employee_When_Confirmed()
    {
        var cut = Render<EmployeeList>();
        cut.WaitForAssertion(() => Assert.Equal(8, cut.FindAll("tbody tr").Count));

        cut.FindAll("button.btn-outline-danger")[0].Click();

        cut.WaitForAssertion(() => Assert.Equal(7, cut.FindAll("tbody tr").Count));
    }

    [Fact]
    public void Delete_Does_Nothing_When_Cancelled()
    {
        JSInterop.Setup<bool>("confirm", _ => true).SetResult(false);
        var cut = Render<EmployeeList>();
        cut.WaitForAssertion(() => Assert.Equal(8, cut.FindAll("tbody tr").Count));

        cut.FindAll("button.btn-outline-danger")[0].Click();

        Assert.Equal(8, cut.FindAll("tbody tr").Count);
    }
}
