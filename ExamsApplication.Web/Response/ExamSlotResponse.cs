namespace ExamsApplication.Web.Response;

public record ExamSlotResponse(Guid Id, DateTime StartTime, DateTime EndTime, string SessionType, Guid CourseId);
