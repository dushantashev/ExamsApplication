using ExamsApplication.Domain.Models;
using ExamsApplication.Web.Response;

namespace ExamsApplication.Web.Extensions;

public static class ExamAttemptExtensions
{
    public static ExamAttemptResponse ToResponse(this ExamAttempt examAttempt) =>
        new(examAttempt.Id, examAttempt.Grade, examAttempt.UserId, examAttempt.ExamSlotId, examAttempt.CourseId);
}
