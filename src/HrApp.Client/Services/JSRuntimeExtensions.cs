using Microsoft.JSInterop;

namespace HrApp.Client.Services;

/// <summary>Helpers for browser dialogs.</summary>
public static class JSRuntimeExtensions
{
    /// <summary>Shows the browser <c>confirm</c> dialog. Returns <c>false</c> if the dialog can't be shown.</summary>
    public static async Task<bool> ConfirmAsync(this IJSRuntime js, string message)
    {
        ArgumentNullException.ThrowIfNull(js);

        try
        {
            return await js.InvokeAsync<bool>("confirm", message);
        }
        catch (JSException)
        {
            return false;
        }
    }
}
