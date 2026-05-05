namespace ExamsApplication.Web.Response;

public record TeachesResponse(Guid Id, DateTime StartDate, DateTime EndDate, string UserId, Guid CourseId);
