namespace ExamsApplication.Web.Response;

public record ExamAttemptResponse(Guid Id, int Grade, string UserId, Guid ExamSlotId, Guid CourseId);
