using HrApp.Components;
using HrApp.Data;
using HrApp.Endpoints;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Catch missing or mis-scoped DI registrations at startup in every environment.
builder.Host.UseDefaultServiceProvider(options =>
{
    options.ValidateOnBuild = true;
    options.ValidateScopes = true;
});

builder.Services.AddRazorComponents()
    .AddInteractiveWebAssemblyComponents();

builder.Services.AddProblemDetails();
builder.Services.AddDbContext<HrDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("HrDb")));

var app = builder.Build();

// Create the SQLite database and add sample data on first run.
using (var scope = app.Services.CreateScope())
{
    SeedData.Initialize(scope.ServiceProvider.GetRequiredService<HrDbContext>());
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.UseAntiforgery();

app.MapStaticAssets();

// JSON API used by the Blazor WebAssembly client.
var api = app.MapGroup("/api").WithMetadata(new SkipStatusCodePagesAttribute());
api.MapDashboardEndpoints();
api.MapDepartmentEndpoints();
api.MapEmployeeEndpoints();

app.MapRazorComponents<App>()
    .AddInteractiveWebAssemblyRenderMode()
    .AddAdditionalAssemblies(typeof(HrApp.Client._Imports).Assembly);

app.Run();

// Exposes Program to the integration tests (WebApplicationFactory).
public partial class Program;
