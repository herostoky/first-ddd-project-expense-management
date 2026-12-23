namespace ExpenseManagement.FunctionalTests.ApiEndpoints;

[Collection("Sequential")]
public class HealthCheck(CustomWebApplicationFactory<Program> factory) : IClassFixture<CustomWebApplicationFactory<Program>>
{
  private readonly HttpClient _client = factory.CreateClient();

  // Exercises the Aspire ServiceDefaults liveness endpoint wired up in Program.cs
  // (mapped only in the Development environment, which the factory forces).
  [Fact]
  public async Task HealthEndpointReturnsSuccess()
  {
    var response = await _client.GetAsync("/health");

    response.EnsureSuccessStatusCode();
  }
}
