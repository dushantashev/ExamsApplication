namespace ExamsApplication.Domain.Dto;

public class ExamSlotDto
{
    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
    public string SessionType { get; set; } = string.Empty;
    public Guid CourseId { get; set; }
}
