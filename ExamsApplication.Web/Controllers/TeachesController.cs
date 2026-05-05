using ExamsApplication.Web.Mapper;
using ExamsApplication.Web.Request;
using ExamsApplication.Web.Response;
using Microsoft.AspNetCore.Mvc;

namespace ExamsApplication.Web.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TeachesController(TeachesMapperService mapperService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<TeachesResponse>>> GetAll() =>
        Ok(await mapperService.GetAllAsync());

    [HttpGet("paged")]
    public async Task<ActionResult<PaginatedResponse<TeachesResponse>>> GetPaged([FromQuery] PaginatedRequest request) =>
        Ok(await mapperService.GetPagedAsync(request));

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<TeachesResponse>> GetById(Guid id) =>
        Ok(await mapperService.GetByIdAsync(id));

    [HttpPost]
    public async Task<ActionResult<TeachesResponse>> Create([FromBody] CreateTeachesRequest request) =>
        Ok(await mapperService.CreateAsync(request));

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<TeachesResponse>> Update(Guid id, [FromBody] UpdateTeachesRequest request) =>
        Ok(await mapperService.UpdateAsync(id, request));

    [HttpDelete("{id:guid}")]
    public async Task<ActionResult<TeachesResponse>> Delete(Guid id) =>
        Ok(await mapperService.DeleteAsync(id));
}
