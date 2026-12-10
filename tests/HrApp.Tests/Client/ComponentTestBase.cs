using Bunit;
using HrApp.Client.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.DependencyInjection;

namespace HrApp.Tests.Client;

/// <summary>
/// Renders Blazor components with bUnit, wired to the real API running in memory,
/// so component tests exercise the full client → API → database path.
/// </summary>
public abstract class ComponentTestBase : BunitContext
{
    private readonly HrAppFactory factory = new();

    protected ComponentTestBase()
    {
        Services.AddSingleton(factory.CreateClient());
        Services.AddScoped<EmployeeApiClient>();
        Services.AddScoped<DepartmentApiClient>();

        // Answer "yes" to window.confirm(...) prompts by default.
        JSInterop.Setup<bool>("confirm", _ => true).SetResult(true);
    }

    protected NavigationManager Navigation => Services.GetRequiredService<NavigationManager>();

    protected EmployeeApiClient EmployeeApi => Services.GetRequiredService<EmployeeApiClient>();

    protected DepartmentApiClient DepartmentApi => Services.GetRequiredService<DepartmentApiClient>();

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        if (disposing)
        {
            factory.Dispose();
        }
    }
}
