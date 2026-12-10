using System.Net.Http.Json;
using HrApp.Shared;

namespace HrApp.Client.Services;

public class EmployeeApiClient(HttpClient http)
{
    public async Task<List<EmployeeDto>> GetAllAsync(string? search = null, int? departmentId = null)
    {
        var query = new List<string>();
        if (!string.IsNullOrWhiteSpace(search))
        {
            query.Add($"search={Uri.EscapeDataString(search)}");
        }
        if (departmentId is not null)
        {
            query.Add($"departmentId={departmentId}");
        }

        var url = query.Count == 0 ? "api/employees" : $"api/employees?{string.Join('&', query)}";
        return await http.GetFromJsonAsync<List<EmployeeDto>>(url) ?? [];
    }

    public async Task<EmployeeDto?> GetAsync(int id)
    {
        var response = await http.GetAsync($"api/employees/{id}");
        return response.IsSuccessStatusCode ? await response.Content.ReadFromJsonAsync<EmployeeDto>() : null;
    }

    public async Task<DashboardSummary?> GetDashboardAsync() =>
        await http.GetFromJsonAsync<DashboardSummary>("api/dashboard");

    public async Task<ApiResult> CreateAsync(EmployeeEditModel model) =>
        await ApiResult.FromResponseAsync(await http.PostAsJsonAsync("api/employees", model));

    public async Task<ApiResult> UpdateAsync(int id, EmployeeEditModel model) =>
        await ApiResult.FromResponseAsync(await http.PutAsJsonAsync($"api/employees/{id}", model));

    public async Task<ApiResult> DeleteAsync(int id) =>
        await ApiResult.FromResponseAsync(await http.DeleteAsync($"api/employees/{id}"));
}
