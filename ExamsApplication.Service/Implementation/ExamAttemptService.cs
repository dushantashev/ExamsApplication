using ExamsApplication.Domain.Dto;
using ExamsApplication.Domain.Models;
using ExamsApplication.Repository.Interfaces;
using ExamsApplication.Service.Interface;

namespace ExamsApplication.Service.Implementation;

public class ExamAttemptService(IRepository<ExamAttempt> repository) : IExamAttemptService
{
    public async Task<ExamAttempt> GetByIdNotNullAsync(Guid id)
    {
        var examAttempt = await repository.GetAsync(x => x, x => x.Id == id);
        if (examAttempt is null) throw new KeyNotFoundException($"ExamAttempt with id {id} not found.");
        return examAttempt;
    }

    public async Task<List<ExamAttempt>> GetAllAsync() =>
        await repository.GetAllAsync(x => x);

    public async Task<ExamAttempt> CreateAsync(ExamAttemptDto dto)
    {
        var examAttempt = new ExamAttempt
        {
            Grade = dto.Grade,
            UserId = dto.UserId,
            ExamSlotId = dto.ExamSlotId,
            CourseId = dto.CourseId
        };
        return await repository.InsertAsync(examAttempt);
    }

    public async Task<ExamAttempt> UpdateAsync(Guid id, ExamAttemptDto dto)
    {
        var examAttempt = await GetByIdNotNullAsync(id);
        examAttempt.Grade = dto.Grade;
        examAttempt.UserId = dto.UserId;
        examAttempt.ExamSlotId = dto.ExamSlotId;
        examAttempt.CourseId = dto.CourseId;
        return await repository.UpdateAsync(examAttempt);
    }

    public async Task<ExamAttempt> DeleteAsync(Guid id)
    {
        var examAttempt = await GetByIdNotNullAsync(id);
        return await repository.DeleteAsync(examAttempt);
    }

    public async Task<PaginatedResult<ExamAttempt>> GetPagedAsync(int pageNumber, int pageSize) =>
        await repository.GetAllPagedAsync(x => x, pageNumber, pageSize);
}
