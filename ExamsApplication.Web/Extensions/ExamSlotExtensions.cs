using ExamsApplication.Domain.Models;
using ExamsApplication.Web.Response;

namespace ExamsApplication.Web.Extensions;

public static class ExamSlotExtensions
{
    public static ExamSlotResponse ToResponse(this ExamSlot examSlot) =>
        new(examSlot.Id, examSlot.StartTime, examSlot.EndTime, examSlot.SessionType.ToString(), examSlot.CourseId);
}
