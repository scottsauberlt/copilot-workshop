using Bunit;
using HrApp.Client.Pages;

namespace HrApp.Tests.Client;

public sealed class HomePageTests : ComponentTestBase
{
    [Fact]
    public void Shows_Totals_And_Recent_Hires()
    {
        var cut = Render<Home>();

        cut.WaitForAssertion(() => Assert.Equal("8", cut.Find("[data-testid=total-employees]").TextContent));
        var recentHires = cut.FindAll("tbody tr");
        Assert.Equal(5, recentHires.Count);
        Assert.Contains("Warren Buffett", recentHires[0].TextContent);
    }
}
