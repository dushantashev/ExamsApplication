using ExamsApplication.Domain.Dto;
using ExamsApplication.Domain.Models;

namespace ExamsApplication.Service.Interface;

public interface IExamAttemptService
{
    Task<ExamAttempt> GetByIdNotNullAsync(Guid id);
    Task<List<ExamAttempt>> GetAllAsync();
    Task<ExamAttempt> CreateAsync(ExamAttemptDto dto);
    Task<ExamAttempt> UpdateAsync(Guid id, ExamAttemptDto dto);
    Task<ExamAttempt> DeleteAsync(Guid id);
    Task<PaginatedResult<ExamAttempt>> GetPagedAsync(int pageNumber, int pageSize);
}
