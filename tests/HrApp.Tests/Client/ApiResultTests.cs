using System.Net;
using System.Text;
using HrApp.Client.Services;

namespace HrApp.Tests.Client;

public sealed class ApiResultTests
{
    [Fact]
    public async Task Success_Response_Succeeds()
    {
        using var response = new HttpResponseMessage(HttpStatusCode.NoContent);

        var result = await ApiResult.FromResponseAsync(response);

        Assert.True(result.Succeeded);
    }

    [Fact]
    public async Task Non_Json_Error_Falls_Back_To_Status_Code_Message()
    {
        using var response = new HttpResponseMessage(HttpStatusCode.InternalServerError)
        {
            Content = new StringContent("<html>oops</html>", Encoding.UTF8, "text/html")
        };

        var result = await ApiResult.FromResponseAsync(response);

        Assert.False(result.Succeeded);
        Assert.Equal("Request failed (500).", result.ErrorMessage);
        Assert.Empty(result.ValidationErrors);
    }

    [Fact]
    public async Task Problem_Without_Detail_Uses_Title()
    {
        using var response = new HttpResponseMessage(HttpStatusCode.Conflict)
        {
            Content = new StringContent("""{"title":"Conflict"}""", Encoding.UTF8, "application/problem+json")
        };

        var result = await ApiResult.FromResponseAsync(response);

        Assert.Equal("Conflict", result.ErrorMessage);
    }
}
