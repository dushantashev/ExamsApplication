using ExamsApplication.Domain.Dto;
using ExamsApplication.Service.Interface;
using ExamsApplication.Web.Extensions;
using ExamsApplication.Web.Request;
using ExamsApplication.Web.Response;

namespace ExamsApplication.Web.Mapper;

public class ExamSlotMapperService(IExamSlotService examSlotService)
{
    public async Task<ExamSlotResponse> GetByIdAsync(Guid id) =>
        (await examSlotService.GetByIdNotNullAsync(id)).ToResponse();

    public async Task<List<ExamSlotResponse>> GetAllAsync(string? sessionType) =>
        (await examSlotService.GetAllAsync(sessionType)).Select(e => e.ToResponse()).ToList();

    public async Task<ExamSlotResponse> CreateAsync(CreateExamSlotRequest request)
    {
        var dto = new ExamSlotDto
        {
            StartTime = request.StartTime,
            EndTime = request.EndTime,
            SessionType = request.SessionType,
            CourseId = request.CourseId
        };
        return (await examSlotService.CreateAsync(dto)).ToResponse();
    }

    public async Task<ExamSlotResponse> UpdateAsync(Guid id, UpdateExamSlotRequest request)
    {
        var dto = new ExamSlotDto
        {
            StartTime = request.StartTime,
            EndTime = request.EndTime,
            SessionType = request.SessionType,
            CourseId = request.CourseId
        };
        return (await examSlotService.UpdateAsync(id, dto)).ToResponse();
    }

    public async Task<ExamSlotResponse> DeleteAsync(Guid id) =>
        (await examSlotService.DeleteAsync(id)).ToResponse();

    public async Task<PaginatedResponse<ExamSlotResponse>> GetPagedAsync(PaginatedRequest request) =>
        (await examSlotService.GetPagedAsync(request.PageNumber, request.PageSize))
            .ToPaginatedResponse(e => e.ToResponse());
}
