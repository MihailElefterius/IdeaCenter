using System.Net;
using IdeaCenter.Services;

namespace IdeaCenter.tests;

public class Tests
{
    private IdeaApiClient _client;

    private string? _email = Environment.GetEnvironmentVariable("API_EMAIL");
    private readonly string? _password = Environment.GetEnvironmentVariable("API_PASSWORD");
    private string _baseUrl = "http://144.91.123.158:82/";

    [OneTimeSetUp]
    public async Task Setup()
    {
        _client = new IdeaApiClient();

        if (string.IsNullOrEmpty(_email) ||
            string.IsNullOrEmpty(_password))
        {
            throw new InvalidOperationException("Missing API credentials.");
        }

        await _client.Authenticate(_baseUrl, _email, _password);
    }

    [Test]
    [Order(1)]
    public async Task CreatAnIdeaShouldReturnOkStatus()
    {
        var result = await _client.CreateIdea();

        Assert.That(result, Is.Not.Null);
        Assert.That(result.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        Assert.That(result.Data?.Msg, Is.EqualTo("Successfully created!"));
    }
}