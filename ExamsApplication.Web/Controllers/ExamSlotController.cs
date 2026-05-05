using ExamsApplication.Web.Mapper;
using ExamsApplication.Web.Request;
using ExamsApplication.Web.Response;
using Microsoft.AspNetCore.Mvc;

namespace ExamsApplication.Web.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ExamSlotController(ExamSlotMapperService mapperService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<ExamSlotResponse>>> GetAll([FromQuery] string? sessionType) =>
        Ok(await mapperService.GetAllAsync(sessionType));

    [HttpGet("paged")]
    public async Task<ActionResult<PaginatedResponse<ExamSlotResponse>>> GetPaged([FromQuery] PaginatedRequest request) =>
        Ok(await mapperService.GetPagedAsync(request));

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ExamSlotResponse>> GetById(Guid id) =>
        Ok(await mapperService.GetByIdAsync(id));

    [HttpPost]
    public async Task<ActionResult<ExamSlotResponse>> Create([FromBody] CreateExamSlotRequest request) =>
        Ok(await mapperService.CreateAsync(request));

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<ExamSlotResponse>> Update(Guid id, [FromBody] UpdateExamSlotRequest request) =>
        Ok(await mapperService.UpdateAsync(id, request));

    [HttpDelete("{id:guid}")]
    public async Task<ActionResult<ExamSlotResponse>> Delete(Guid id) =>
        Ok(await mapperService.DeleteAsync(id));
}
