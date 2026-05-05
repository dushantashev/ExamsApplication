using ExamsApplication.Domain.Dto;
using ExamsApplication.Domain.Enum;
using ExamsApplication.Domain.Models;
using ExamsApplication.Repository.Interfaces;
using ExamsApplication.Service.Interface;

namespace ExamsApplication.Service.Implementation;

public class ExamSlotService(IRepository<ExamSlot> repository) : IExamSlotService
{
    public async Task<ExamSlot> GetByIdNotNullAsync(Guid id)
    {
        var examSlot = await repository.GetAsync(x => x, x => x.Id == id);
        if (examSlot is null) throw new KeyNotFoundException($"ExamSlot with id {id} not found.");
        return examSlot;
    }

    public async Task<List<ExamSlot>> GetAllAsync(string? sessionType)
    {
        if (sessionType is not null && Enum.TryParse<SessionType>(sessionType, true, out var parsed))
            return await repository.GetAllAsync(x => x, x => x.SessionType == parsed);
        return await repository.GetAllAsync(x => x);
    }

    public async Task<ExamSlot> CreateAsync(ExamSlotDto dto)
    {
        var examSlot = new ExamSlot
        {
            StartTime = dto.StartTime,
            EndTime = dto.EndTime,
            SessionType = Enum.Parse<SessionType>(dto.SessionType, true),
            CourseId = dto.CourseId
        };
        return await repository.InsertAsync(examSlot);
    }

    public async Task<ExamSlot> UpdateAsync(Guid id, ExamSlotDto dto)
    {
        var examSlot = await GetByIdNotNullAsync(id);
        examSlot.StartTime = dto.StartTime;
        examSlot.EndTime = dto.EndTime;
        examSlot.SessionType = Enum.Parse<SessionType>(dto.SessionType, true);
        examSlot.CourseId = dto.CourseId;
        return await repository.UpdateAsync(examSlot);
    }

    public async Task<ExamSlot> DeleteAsync(Guid id)
    {
        var examSlot = await GetByIdNotNullAsync(id);
        return await repository.DeleteAsync(examSlot);
    }

    public async Task<PaginatedResult<ExamSlot>> GetPagedAsync(int pageNumber, int pageSize) =>
        await repository.GetAllPagedAsync(x => x, pageNumber, pageSize);
}
