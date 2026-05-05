using ExamsApplication.Domain.Dto;
using ExamsApplication.Domain.Models;

namespace ExamsApplication.Service.Interface;

public interface ITeachesService
{
    Task<Teaches> GetByIdNotNullAsync(Guid id);
    Task<List<Teaches>> GetAllAsync();
    Task<Teaches> CreateAsync(TeachesDto dto);
    Task<Teaches> UpdateAsync(Guid id, TeachesDto dto);
    Task<Teaches> DeleteAsync(Guid id);
    Task<PaginatedResult<Teaches>> GetPagedAsync(int pageNumber, int pageSize);
}
