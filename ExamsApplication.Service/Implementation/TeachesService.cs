using ExamsApplication.Domain.Dto;
using ExamsApplication.Domain.Models;
using ExamsApplication.Repository.Interfaces;
using ExamsApplication.Service.Interface;

namespace ExamsApplication.Service.Implementation;

public class TeachesService(IRepository<Teaches> repository) : ITeachesService
{
    public async Task<Teaches> GetByIdNotNullAsync(Guid id)
    {
        var teaches = await repository.GetAsync(x => x, x => x.Id == id);
        if (teaches is null) throw new KeyNotFoundException($"Teaches record with id {id} not found.");
        return teaches;
    }

    public async Task<List<Teaches>> GetAllAsync() =>
        await repository.GetAllAsync(x => x);

    public async Task<Teaches> CreateAsync(TeachesDto dto)
    {
        var teaches = new Teaches
        {
            StartDate = dto.StartDate,
            EndDate = dto.EndDate,
            UserId = dto.UserId,
            CourseId = dto.CourseId
        };
        return await repository.InsertAsync(teaches);
    }

    public async Task<Teaches> UpdateAsync(Guid id, TeachesDto dto)
    {
        var teaches = await GetByIdNotNullAsync(id);
        teaches.StartDate = dto.StartDate;
        teaches.EndDate = dto.EndDate;
        teaches.UserId = dto.UserId;
        teaches.CourseId = dto.CourseId;
        return await repository.UpdateAsync(teaches);
    }

    public async Task<Teaches> DeleteAsync(Guid id)
    {
        var teaches = await GetByIdNotNullAsync(id);
        return await repository.DeleteAsync(teaches);
    }

    public async Task<PaginatedResult<Teaches>> GetPagedAsync(int pageNumber, int pageSize) =>
        await repository.GetAllPagedAsync(x => x, pageNumber, pageSize);
}
