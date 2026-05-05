namespace ExamsApplication.Web.Request;

public record CreateTeachesRequest(DateTime StartDate, DateTime EndDate, string UserId, Guid CourseId);
public record UpdateTeachesRequest(DateTime StartDate, DateTime EndDate, string UserId, Guid CourseId);
