using System.Net;

namespace ExpenseManagement.FunctionalTests.ApiEndpoints;

[Collection("Sequential")]
public class UserSignUp(CustomWebApplicationFactory<Program> factory) : IClassFixture<CustomWebApplicationFactory<Program>>
{
  private readonly HttpClient _client = factory.CreateClient();

  [Fact]
  public async Task ReturnsOk()
  {
    var response = await _client.PostAsync("/api/User/signup", content: null);

    response.EnsureSuccessStatusCode();
    Assert.Equal(HttpStatusCode.OK, response.StatusCode);
  }
}
