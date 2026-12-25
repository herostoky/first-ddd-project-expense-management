using Aspire.Hosting;

namespace ExpenseManagement.AspireTests.Tests;

public class AspireIntegrationTests
{
    // Builds the app host model (without starting any resources) and asserts the single-stack
    // wiring: the "api" resource is present and the removed "web" resource is gone.
    // See https://learn.microsoft.com/en-us/dotnet/aspire/testing/write-your-first-test?pivots=xunit
    [Fact]
    public async Task AppHost_defines_the_api_resource_and_not_web()
    {
        var appHost = await DistributedApplicationTestingBuilder
            .CreateAsync<Projects.ExpenseManagement_AspireHost>();

        var resourceNames = appHost.Resources.Select(resource => resource.Name).ToList();

        Assert.Contains("api", resourceNames);
        Assert.DoesNotContain("web", resourceNames);
    }
}
