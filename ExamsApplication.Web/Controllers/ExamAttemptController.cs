using ExamsApplication.Web.Mapper;
using ExamsApplication.Web.Request;
using ExamsApplication.Web.Response;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace ExamsApplication.Web.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ExamAttemptController(ExamAttemptMapperService mapperService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<ExamAttemptResponse>>> GetAll() =>
        Ok(await mapperService.GetAllAsync());

    [HttpGet("paged")]
    public async Task<ActionResult<PaginatedResponse<ExamAttemptResponse>>> GetPaged([FromQuery] PaginatedRequest request) =>
        Ok(await mapperService.GetPagedAsync(request));
    
    [EnableRateLimiting("fixed")]
    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ExamAttemptResponse>> GetById(Guid id) =>
        Ok(await mapperService.GetByIdAsync(id));

    [HttpPost]
    public async Task<ActionResult<ExamAttemptResponse>> Create([FromBody] CreateExamAttemptRequest request) =>
        Ok(await mapperService.CreateAsync(request));

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<ExamAttemptResponse>> Update(Guid id, [FromBody] UpdateExamAttemptRequest request) =>
        Ok(await mapperService.UpdateAsync(id, request));

    [HttpDelete("{id:guid}")]
    public async Task<ActionResult<ExamAttemptResponse>> Delete(Guid id) =>
        Ok(await mapperService.DeleteAsync(id));
}
