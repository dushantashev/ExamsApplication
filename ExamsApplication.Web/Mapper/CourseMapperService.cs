using ExamsApplication.Domain.Dto;
using ExamsApplication.Service.Interface;
using ExamsApplication.Web.Extensions;
using ExamsApplication.Web.Request;
using ExamsApplication.Web.Response;

namespace ExamsApplication.Web.Mapper;

public class CourseMapperService(ICourseService courseService)
{
    public async Task<CourseResponse> GetByIdAsync(Guid id) =>
        (await courseService.GetByIdNotNullAsync(id)).ToResponse();

    public async Task<List<CourseResponse>> GetAllAsync() =>
        (await courseService.GetAllAsync()).Select(c => c.ToResponse()).ToList();

    public async Task<CourseResponse> CreateAsync(CreateCourseRequest request)
    {
        var dto = new CourseDto { Title = request.Title, Credits = request.Credits };
        return (await courseService.CreateAsync(dto)).ToResponse();
    }

    public async Task<CourseResponse> UpdateAsync(Guid id, UpdateCourseRequest request)
    {
        var dto = new CourseDto { Title = request.Title, Credits = request.Credits };
        return (await courseService.UpdateAsync(id, dto)).ToResponse();
    }

    public async Task<CourseResponse> DeleteAsync(Guid id) =>
        (await courseService.DeleteAsync(id)).ToResponse();

    public async Task<PaginatedResponse<CourseResponse>> GetPagedAsync(PaginatedRequest request) =>
        (await courseService.GetPagedAsync(request.PageNumber, request.PageSize))
            .ToPaginatedResponse(c => c.ToResponse());
}
