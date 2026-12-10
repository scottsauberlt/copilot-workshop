using Bunit;
using HrApp.Client.Services;
using Microsoft.JSInterop;

namespace HrApp.Tests.Client;

public sealed class JSRuntimeExtensionsTests : BunitContext
{
    [Fact]
    public async Task Confirm_Returns_The_Users_Choice()
    {
        JSInterop.Setup<bool>("confirm", _ => true).SetResult(true);

        Assert.True(await JSInterop.JSRuntime.ConfirmAsync("Delete?"));
    }

    [Fact]
    public async Task Confirm_Returns_False_When_The_Dialog_Fails()
    {
        JSInterop.Setup<bool>("confirm", _ => true).SetException(new JSException("confirm is not available"));

        Assert.False(await JSInterop.JSRuntime.ConfirmAsync("Delete?"));
    }
}
