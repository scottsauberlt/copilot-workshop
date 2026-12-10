using HrApp.Client.Services;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

var builder = WebAssemblyHostBuilder.CreateDefault(args);

// Catch missing or mis-scoped DI registrations when the app starts.
builder.ConfigureContainer(new DefaultServiceProviderFactory(new ServiceProviderOptions
{
    ValidateOnBuild = true,
    ValidateScopes = true,
}));

// The API is hosted by the same server that serves this app, so use the app's base address.
builder.Services.AddScoped(_ => new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });
builder.Services.AddScoped<EmployeeApiClient>();
builder.Services.AddScoped<DepartmentApiClient>();

await builder.Build().RunAsync();
