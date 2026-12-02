using System.Net;
using IdeaCenter.Services;

namespace IdeaCenter.tests;

public class Tests
{
    private IdeaApiClient _client;

    private string? _email = Environment.GetEnvironmentVariable("API_EMAIL");
    private readonly string? _password = Environment.GetEnvironmentVariable("API_PASSWORD");
    private string? _baseUrl = "http://144.91.123.158:82/";
    private string? lastIdeaId;

    [OneTimeSetUp]
    public async Task Setup()
    {
        _client = new IdeaApiClient();

        if (string.IsNullOrEmpty(_email) ||
            string.IsNullOrEmpty(_password)||
            string.IsNullOrEmpty(_baseUrl))
        {
            throw new InvalidOperationException("Missing API credentials.");
        }

        await _client.Authenticate(_baseUrl, _email, _password);
    }

    [Test]
    [Order(1)]
    public async Task CreatAnIdeaShouldReturnOkStatus()
    {
        //Act and Assert
        var result = await _client.CreateAnIdea();
        Assert.That(result, Is.Not.Null);
        Assert.That(result.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        Assert.That(result.Data?.Msg, Is.EqualTo("Successfully created!"));
    }

    [Test]
    [Order(2)]
    public async Task GetAllIdeasShouldReturnOkStatus()
    {
        //Act and Assert
        var result = await _client.GetAllIdeas();
        Assert.That(result.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        Assert.That(result.Data?.Length, Is.GreaterThan(0));
        lastIdeaId = await _client.GetLastIdeaId();
    }

    [Test]
    [Order(3)]
    public async Task EditLastCreatedIdeaShouldReturnOk()
    {
        //Act && Assert
        var result = await _client.EditAnIdea();
        Assert.That(result.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        Assert.That(result.Data?.Msg, Is.EqualTo("Edited successfully"));
    }

    [Test]
    [Order(4)]
    public async Task DeleteLastCreatedIdeaShouldReturnOk()
    {
        //Act && Assert
        var result = await _client.DeleteAnIdea();
        Assert.That(result.StatusCode, Is.EqualTo(HttpStatusCode.OK));
        Assert.That(result.Data,Is.EqualTo("The idea is deleted!"));
    }
    [Test]
    [Order(5)]
    public async Task CreateAnIdeaShouldReturnBadRequestStatus()
    {
        //Act and Assert
        var result = await _client.CreateAnIdeaWithMissingFields();
        Assert.That(result.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
    }
    [Test]
    [Order(5)]
    public async Task EditAnIdeaShouldReturnBadRequestStatusWhenIdeaWasNotFoundById()
    {
        //Act and Assert
        var result = await _client.EditAnIdeaWithMissingId();
        Assert.That(result.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
        Assert.That(result.Content,Does.Contain("There is no such idea!"));
    }
    [Test]
    [Order(5)]
    public async Task DeleteAnIdeaShouldReturnBadRequestStatusWhenIdeaWasNotFoundById()
    {
        //Act and Assert
        var result = await _client.DeleteAnIdeaWithoutAnId();
        Assert.That(result.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
        Assert.That(result.Content,Does.Contain("There is no such idea!"));
    }
}