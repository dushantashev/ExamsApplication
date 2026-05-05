namespace ExamsApplication.Web.Request;

public record CreateExamAttemptRequest(int Grade, string UserId, Guid ExamSlotId, Guid CourseId);
public record UpdateExamAttemptRequest(int Grade, string UserId, Guid ExamSlotId, Guid CourseId);
