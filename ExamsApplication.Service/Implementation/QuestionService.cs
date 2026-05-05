using ExamsApplication.Domain.Dto;
using ExamsApplication.Service.Interface;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;

namespace ExamsApplication.Service.Implementation;

public class QuestionService : IQuestionService
{
    private readonly QuestionApiClient _questionApiClient;
    private readonly IMemoryCache _memoryCache;
    private readonly ILogger<QuestionService> _logger;

    public QuestionService(
        QuestionApiClient questionApiClient,
        IMemoryCache memoryCache,
        ILogger<QuestionService> logger)
    {
        _questionApiClient = questionApiClient;
        _memoryCache = memoryCache;
        _logger = logger;
    }

    public async Task<List<QuestionDto>> GetQuestionsForAttemptAsync(Guid attemptId)
    {
        
        var cacheKey = $"questions-api:{attemptId}";

       
        if (_memoryCache.TryGetValue(cacheKey, out List<QuestionDto>? cached))
        {
            _logger.LogDebug("Cache hit for attempt {AttemptId}", attemptId);
            return cached!;
        }

       
        var questions = await _questionApiClient.GetQuestionsForAttempt(attemptId);

       
        _memoryCache.Set(cacheKey, questions, TimeSpan.FromHours(1));

        _logger.LogInformation("Questions cached for attempt {AttemptId}", attemptId);

        return questions;
    }
}