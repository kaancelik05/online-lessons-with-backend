using System.Net.Http.Json;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using OnlineLessons.Api.Contracts.Auth;
using OnlineLessons.Api.Contracts.Progress;
using Xunit;

namespace OnlineLessons.Api.Tests;

public sealed class CourseApiTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;

    public CourseApiTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory.WithWebHostBuilder(_ => { });
    }

    private async Task<HttpClient> CreateAuthenticatedClientAsync()
    {
        var client = _factory.CreateClient();

        var registerResponse = await client.PostAsJsonAsync(
            "/api/auth/register",
            new RegisterRequest("test-user@example.com", "Password!23", "Test User"));

        registerResponse.EnsureSuccessStatusCode();

        var auth = await registerResponse.Content.ReadFromJsonAsync<AuthResponseDto>();
        auth.Should().NotBeNull();

        client.DefaultRequestHeaders.Authorization =
            new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", auth!.AccessToken);

        return client;
    }

    [Fact]
    public async Task Enrollment_flow_should_return_progress()
    {
        var client = await CreateAuthenticatedClientAsync();

        var courses = await client.GetFromJsonAsync<List<CourseProgressResponse>>("/api/courses");
        courses.Should().NotBeEmpty();

        var courseId = courses![0].CourseId;

        var enroll = await client.PostAsync($"/api/me/courses/{courseId}/enroll", null);
        enroll.EnsureSuccessStatusCode();

        var progress = await client.GetFromJsonAsync<CourseProgressResponse>($"/api/me/courses/{courseId}");
        progress.Should().NotBeNull();
        progress!.Modules.Should().NotBeEmpty();
    }
}
