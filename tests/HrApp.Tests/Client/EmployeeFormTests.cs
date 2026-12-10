using Bunit;
using HrApp.Client.Pages.Employees;

namespace HrApp.Tests.Client;

public sealed class EmployeeFormTests : ComponentTestBase
{
    [Fact]
    public async Task Creating_A_Valid_Employee_Saves_And_Returns_To_List()
    {
        var cut = Render<EmployeeForm>();
        cut.WaitForAssertion(() => Assert.Equal(5, cut.FindAll("#department option").Count));

        cut.Find("#firstName").Change("Katherine");
        cut.Find("#lastName").Change("Johnson");
        cut.Find("#email").Change("katherine.johnson@contoso.com");
        cut.Find("#jobTitle").Change("Data Scientist");
        cut.Find("#department").Change("1");
        cut.Find("#salary").Change("110000");
        cut.Find("form").Submit();

        cut.WaitForAssertion(() => Assert.EndsWith("/employees", Navigation.Uri, StringComparison.Ordinal));
        var saved = Assert.Single(await EmployeeApi.GetAllAsync("katherine"));
        Assert.Equal("Engineering", saved.DepartmentName);
    }

    [Fact]
    public void Submitting_An_Empty_Form_Shows_Validation_Errors()
    {
        var cut = Render<EmployeeForm>();
        cut.WaitForAssertion(() => cut.Find("form"));

        cut.Find("form").Submit();

        cut.WaitForAssertion(() => Assert.Contains("Please select a department.", cut.Markup));
        Assert.NotEmpty(cut.FindAll(".validation-message"));
        Assert.DoesNotContain("/employees", Navigation.Uri, StringComparison.Ordinal);
    }

    [Fact]
    public void Editing_With_A_Duplicate_Email_Shows_Server_Error()
    {
        var cut = Render<EmployeeForm>(p => p.Add(c => c.Id, 1));
        cut.WaitForAssertion(() => Assert.Equal("Ada", cut.Find("#firstName").GetAttribute("value")));

        cut.Find("#email").Change("grace.hopper@contoso.com");
        cut.Find("form").Submit();

        cut.WaitForAssertion(() => Assert.Contains("An employee with this email already exists.", cut.Find(".alert-danger").TextContent));
    }

    [Fact]
    public async Task Editing_An_Employee_Saves_Changes()
    {
        var cut = Render<EmployeeForm>(p => p.Add(c => c.Id, 3));
        cut.WaitForAssertion(() => Assert.Equal("Linus", cut.Find("#firstName").GetAttribute("value")));

        cut.Find("#jobTitle").Change("Senior Software Engineer");
        cut.Find("form").Submit();

        cut.WaitForAssertion(() => Assert.EndsWith("/employees", Navigation.Uri, StringComparison.Ordinal));
        var updated = await EmployeeApi.GetAsync(3);
        Assert.Equal("Senior Software Engineer", updated!.JobTitle);
    }

    [Fact]
    public void Editing_An_Unknown_Employee_Returns_To_List()
    {
        var cut = Render<EmployeeForm>(p => p.Add(c => c.Id, 999));

        cut.WaitForAssertion(() => Assert.EndsWith("/employees", Navigation.Uri, StringComparison.Ordinal));
    }
}
