using System.Net.Http.Json;
using ExamsApplication.Domain.Dto;
using ExamsApplication.Domain.Models;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace ExamsApplication.Service.Implementation;

public class QuestionApiClient
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<QuestionApiClient> _logger;
    private readonly ExternalApiSettings _settings;

    public QuestionApiClient(
        HttpClient httpClient,
        ILogger<QuestionApiClient> logger,
        IOptions<ExternalApiSettings> settings)
    {
        _httpClient = httpClient;
        _logger = logger;
        _settings = settings.Value;
    }

    public async Task<List<QuestionDto>> GetQuestionsForAttempt(Guid attemptId)
    {
        try
        {
            var url = $"api/attemptquestions/byattempt/{attemptId}/paged?page=1&pageSize=5";

            var request = new HttpRequestMessage(HttpMethod.Get, url);
            request.Headers.Add("X-Api-Key", _settings.ApiKey);

            var response = await _httpClient.SendAsync(request);

            response.EnsureSuccessStatusCode();

            var result = await response.Content.ReadFromJsonAsync<PaginatedResult<QuestionDto>>();

            return result?.Items ?? new List<QuestionDto>();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching questions for attempt {AttemptId}", attemptId);
            return new List<QuestionDto>();
        }
    }
}