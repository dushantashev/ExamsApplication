namespace ExamsApplication.Domain.Dto;

public class ExamAttemptDto
{
    public int Grade { get; set; }
    public string UserId { get; set; } = string.Empty;
    public Guid ExamSlotId { get; set; }
    public Guid CourseId { get; set; }
}
