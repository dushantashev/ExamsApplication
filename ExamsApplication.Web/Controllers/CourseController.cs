using ExamsApplication.Web.Mapper;
using ExamsApplication.Web.Request;
using ExamsApplication.Web.Response;
using Microsoft.AspNetCore.Mvc;

namespace ExamsApplication.Web.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CourseController(CourseMapperService mapperService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<CourseResponse>>> GetAll() =>
        Ok(await mapperService.GetAllAsync());

    [HttpGet("paged")]
    public async Task<ActionResult<PaginatedResponse<CourseResponse>>> GetPaged([FromQuery] PaginatedRequest request) =>
        Ok(await mapperService.GetPagedAsync(request));

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<CourseResponse>> GetById(Guid id) =>
        Ok(await mapperService.GetByIdAsync(id));

    [HttpPost]
    public async Task<ActionResult<CourseResponse>> Create([FromBody] CreateCourseRequest request) =>
        Ok(await mapperService.CreateAsync(request));

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<CourseResponse>> Update(Guid id, [FromBody] UpdateCourseRequest request) =>
        Ok(await mapperService.UpdateAsync(id, request));

    [HttpDelete("{id:guid}")]
    public async Task<ActionResult<CourseResponse>> Delete(Guid id) =>
        Ok(await mapperService.DeleteAsync(id));
}
