using IdeaCenter.Models;
using RestSharp;
using RestSharp.Authenticators;

namespace IdeaCenter.Services;

public class IdeaApiClient
{
    private RestClient _restClient = new();

    public async Task Authenticate(string baseUrl, string email, string password)
    {
        _restClient = new RestClient(baseUrl);
        RestRequest request = new RestRequest("/api/User/Authentication", Method.Post);
        request.AddJsonBody(new
        {
            email,
            password
        });

        RestResponse<AuthDto> response = await _restClient.ExecuteAsync<AuthDto>(request);

        if (response.Data == null || response.Data.AccessToken == null)
        {
            throw new InvalidOperationException("Authentication failed: Null reference");
        }

        string token = response.Data.AccessToken;

        RestClientOptions options = new RestClientOptions(baseUrl)

        {
            Authenticator = new JwtAuthenticator(token)
        };
        _restClient = new RestClient(options);
    }

    public async Task<RestResponse<ApiResponseDto>> CreateAnIdea()
    {
        RestRequest request = new RestRequest("/api/Idea/Create", Method.Post);
        request.AddJsonBody(new
        {
            Title = "New Title",
            Description = "none",
            Url = ""
        });
        return await _restClient.ExecuteAsync<ApiResponseDto>(request);
    }

    public async Task<RestResponse<IdeaDto[]>> GetAllIdeas()
    {
        RestRequest request = new RestRequest("/api/Idea/All");
        return await _restClient.ExecuteAsync<IdeaDto[]>(request);
    }

    public async Task<string> GetLastIdeaId()
    {
        RestResponse<IdeaDto[]> response = await GetAllIdeas();
        if (response.Data == null || response.Data.Length == 0)
        {
            throw new InvalidOperationException("no value");
        }

        return response.Data[response.Data.Length - 1].Id;
    }

    public async Task<RestResponse<ApiResponseDto>> EditAnIdea()
    {
        RestRequest request = new RestRequest("/api/Idea/Edit", Method.Put);
        request.AddQueryParameter("ideaId", await GetLastIdeaId());

        request.AddJsonBody(new
        {
            Title = "New Title Update",
            Description = "Optional",
            Url = ""
        });
        return await _restClient.ExecuteAsync<ApiResponseDto>(request);
    }

    public async Task<RestResponse<string>> DeleteAnIdea()
    {
        RestRequest request = new RestRequest("/api/Idea/Delete", Method.Delete);
        request.AddQueryParameter("ideaId", await GetLastIdeaId());
        return await _restClient.ExecuteAsync<string>(request);
    }
    
    public async Task<RestResponse<ApiResponseDto>> CreateAnIdeaWithMissingFields()
    {
        RestRequest request = new RestRequest("/api/Idea/Create", Method.Post);
        request.AddJsonBody(new
        {
            title = "",
            url = "",
            description = ""
           
        });
        return await _restClient.ExecuteAsync<ApiResponseDto>(request);
    }
    
    public async Task<RestResponse<ApiResponseDto>> EditAnIdeaWithMissingId()
    {
        RestRequest request = new RestRequest("/api/Idea/Edit", Method.Put);
        request.AddQueryParameter("ideaId","none-existent");
        request.AddJsonBody(new
        {
            title = "New Title",
            url = "",
            description = "none"
           
        });
        
        return await _restClient.ExecuteAsync<ApiResponseDto>(request);
    }
    public async Task<RestResponse<string>> DeleteAnIdeaWithoutAnId()
    {
        RestRequest request = new RestRequest("/api/Idea/Delete", Method.Delete);
        request.AddQueryParameter("ideaId", "none");
        return await _restClient.ExecuteAsync<string>(request);
    }
}