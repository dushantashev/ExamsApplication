using ExamsApplication.Domain.Models;
using ExamsApplication.Web.Response;

namespace ExamsApplication.Web.Extensions;

public static class CourseExtensions
{
    public static CourseResponse ToResponse(this Course course) =>
        new(course.Id, course.Title, course.Credits);
}
