using ExamsApplication.Domain.Models;
using ExamsApplication.Web.Response;

namespace ExamsApplication.Web.Extensions;

public static class TeachesExtensions
{
    public static TeachesResponse ToResponse(this Teaches teaches) =>
        new(teaches.Id, teaches.StartDate, teaches.EndDate, teaches.UserId, teaches.CourseId);
}
