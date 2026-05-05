using ExamsApplication.Domain.Dto;
using ExamsApplication.Service.Implementation;
using ExamsApplication.Service.Interface;
using ExamsApplication.Web.Extensions;
using ExamsApplication.Web.Request;
using ExamsApplication.Web.Response;

namespace ExamsApplication.Web.Mapper;

public class ExamAttemptMapperService(IExamAttemptService examAttemptService,  IQuestionService questionService)
{
    public async Task<object> GetByIdAsync(Guid id)
    {
        var attempt = await examAttemptService.GetByIdNotNullAsync(id);

        var questions = await questionService.GetQuestionsForAttemptAsync(id);

        return new
        {
            attempt = attempt.ToResponse(),
            questions = questions
        };
    }

    public async Task<List<ExamAttemptResponse>> GetAllAsync() =>
        (await examAttemptService.GetAllAsync()).Select(e => e.ToResponse()).ToList();

    public async Task<ExamAttemptResponse> CreateAsync(CreateExamAttemptRequest request)
    {
        var dto = new ExamAttemptDto
        {
            Grade = request.Grade,
            UserId = request.UserId,
            ExamSlotId = request.ExamSlotId,
            CourseId = request.CourseId
        };
        return (await examAttemptService.CreateAsync(dto)).ToResponse();
    }

    public async Task<ExamAttemptResponse> UpdateAsync(Guid id, UpdateExamAttemptRequest request)
    {
        var dto = new ExamAttemptDto
        {
            Grade = request.Grade,
            UserId = request.UserId,
            ExamSlotId = request.ExamSlotId,
            CourseId = request.CourseId
        };
        return (await examAttemptService.UpdateAsync(id, dto)).ToResponse();
    }

    public async Task<ExamAttemptResponse> DeleteAsync(Guid id) =>
        (await examAttemptService.DeleteAsync(id)).ToResponse();

    public async Task<PaginatedResponse<ExamAttemptResponse>> GetPagedAsync(PaginatedRequest request) =>
        (await examAttemptService.GetPagedAsync(request.PageNumber, request.PageSize))
            .ToPaginatedResponse(e => e.ToResponse());
}
