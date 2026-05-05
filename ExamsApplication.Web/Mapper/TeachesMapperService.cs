using ExamsApplication.Domain.Dto;
using ExamsApplication.Service.Interface;
using ExamsApplication.Web.Extensions;
using ExamsApplication.Web.Request;
using ExamsApplication.Web.Response;

namespace ExamsApplication.Web.Mapper;

public class TeachesMapperService(ITeachesService teachesService)
{
    public async Task<TeachesResponse> GetByIdAsync(Guid id) =>
        (await teachesService.GetByIdNotNullAsync(id)).ToResponse();

    public async Task<List<TeachesResponse>> GetAllAsync() =>
        (await teachesService.GetAllAsync()).Select(t => t.ToResponse()).ToList();

    public async Task<TeachesResponse> CreateAsync(CreateTeachesRequest request)
    {
        var dto = new TeachesDto
        {
            StartDate = request.StartDate,
            EndDate = request.EndDate,
            UserId = request.UserId,
            CourseId = request.CourseId
        };
        return (await teachesService.CreateAsync(dto)).ToResponse();
    }

    public async Task<TeachesResponse> UpdateAsync(Guid id, UpdateTeachesRequest request)
    {
        var dto = new TeachesDto
        {
            StartDate = request.StartDate,
            EndDate = request.EndDate,
            UserId = request.UserId,
            CourseId = request.CourseId
        };
        return (await teachesService.UpdateAsync(id, dto)).ToResponse();
    }

    public async Task<TeachesResponse> DeleteAsync(Guid id) =>
        (await teachesService.DeleteAsync(id)).ToResponse();

    public async Task<PaginatedResponse<TeachesResponse>> GetPagedAsync(PaginatedRequest request) =>
        (await teachesService.GetPagedAsync(request.PageNumber, request.PageSize))
            .ToPaginatedResponse(t => t.ToResponse());
}
