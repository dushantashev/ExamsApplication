using ExamsApplication.Domain.Dto;
using ExamsApplication.Domain.Models;
using ExamsApplication.Repository.Interfaces;
using ExamsApplication.Service.Interface;

namespace ExamsApplication.Service.Implementation;

public class CourseService(IRepository<Course> repository) : ICourseService
{
    public async Task<Course> GetByIdNotNullAsync(Guid id)
    {
        var course = await repository.GetAsync(x => x, x => x.Id == id);
        if (course is null) throw new KeyNotFoundException($"Course with id {id} not found.");
        return course;
    }

    public async Task<List<Course>> GetAllAsync() =>
        await repository.GetAllAsync(x => x);

    public async Task<Course> CreateAsync(CourseDto dto)
    {
        var course = new Course
        {
            Title = dto.Title,
            Credits = dto.Credits
        };
        return await repository.InsertAsync(course);
    }

    public async Task<Course> UpdateAsync(Guid id, CourseDto dto)
    {
        var course = await GetByIdNotNullAsync(id);
        course.Title = dto.Title;
        course.Credits = dto.Credits;
        return await repository.UpdateAsync(course);
    }

    public async Task<Course> DeleteAsync(Guid id)
    {
        var course = await GetByIdNotNullAsync(id);
        return await repository.DeleteAsync(course);
    }

    public async Task<PaginatedResult<Course>> GetPagedAsync(int pageNumber, int pageSize) =>
        await repository.GetAllPagedAsync(x => x, pageNumber, pageSize);
}
