using ExamsApplication.Domain.Dto;

namespace ExamsApplication.Service.Interface;

public interface IQuestionService
{
    Task<List<QuestionDto>> GetQuestionsForAttemptAsync(Guid attemptId);
}