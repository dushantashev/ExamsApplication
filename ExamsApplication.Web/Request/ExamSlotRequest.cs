namespace ExamsApplication.Web.Request;

public record CreateExamSlotRequest(DateTime StartTime, DateTime EndTime, string SessionType, Guid CourseId);
public record UpdateExamSlotRequest(DateTime StartTime, DateTime EndTime, string SessionType, Guid CourseId);
