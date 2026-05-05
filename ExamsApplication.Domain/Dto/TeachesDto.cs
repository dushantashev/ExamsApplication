namespace ExamsApplication.Domain.Dto;

public class TeachesDto
{
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public string UserId { get; set; } = string.Empty;
    public Guid CourseId { get; set; }
}
