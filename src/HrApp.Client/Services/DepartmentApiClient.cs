using System.Net.Http.Json;
using HrApp.Shared;

namespace HrApp.Client.Services;

public class DepartmentApiClient(HttpClient http)
{
    public async Task<List<DepartmentDto>> GetAllAsync() =>
        await http.GetFromJsonAsync<List<DepartmentDto>>("api/departments") ?? [];

    public async Task<DepartmentDto?> GetAsync(int id)
    {
        var response = await http.GetAsync($"api/departments/{id}");
        return response.IsSuccessStatusCode ? await response.Content.ReadFromJsonAsync<DepartmentDto>() : null;
    }

    public async Task<ApiResult> CreateAsync(DepartmentEditModel model) =>
        await ApiResult.FromResponseAsync(await http.PostAsJsonAsync("api/departments", model));

    public async Task<ApiResult> UpdateAsync(int id, DepartmentEditModel model) =>
        await ApiResult.FromResponseAsync(await http.PutAsJsonAsync($"api/departments/{id}", model));

    public async Task<ApiResult> DeleteAsync(int id) =>
        await ApiResult.FromResponseAsync(await http.DeleteAsync($"api/departments/{id}"));
}
