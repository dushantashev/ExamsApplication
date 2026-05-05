namespace ExamsApplication.Web.Request;

public record CreateCourseRequest(string Title, decimal Credits);
public record UpdateCourseRequest(string Title, decimal Credits);
