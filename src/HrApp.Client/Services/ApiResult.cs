using System.Net.Http.Json;

namespace HrApp.Client.Services;

/// <summary>
/// The outcome of a create/update/delete call, including any validation errors from the API.
/// </summary>
public class ApiResult
{
    public bool Succeeded { get; init; }
    public string? ErrorMessage { get; init; }
    public IReadOnlyDictionary<string, string[]> ValidationErrors { get; init; } = new Dictionary<string, string[]>();

    public static async Task<ApiResult> FromResponseAsync(HttpResponseMessage response)
    {
        if (response.IsSuccessStatusCode)
        {
            return new ApiResult { Succeeded = true };
        }

        ProblemResponse? problem = null;
        try
        {
            problem = await response.Content.ReadFromJsonAsync<ProblemResponse>();
        }
        catch
        {
            // The response body wasn't a ProblemDetails payload.
        }

        return new ApiResult
        {
            Succeeded = false,
            ErrorMessage = problem?.Detail ?? problem?.Title ?? $"Request failed ({(int)response.StatusCode}).",
            ValidationErrors = problem?.Errors ?? new Dictionary<string, string[]>()
        };
    }

    private sealed record ProblemResponse(string? Title, string? Detail, Dictionary<string, string[]>? Errors);
}
