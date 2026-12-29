using Microsoft.AspNetCore.Mvc;
using Vulcanova.Uonet.Api;
using Vulcanova.Uonet.Api.Common.Models;
using Vulcanova.Uonet.Api.Exams;

namespace Vulcanova.Febe.Controllers.UnitApi;

[Route("febe/05LO/api/mobile/exam")]
public class ExamController : Controller
{
    private static readonly (DayOfWeek Day, Subject Subject, Teacher Teacher, string Type, string Content)[] WeeklyTemplates =
    {
        (DayOfWeek.Monday, Data.Subjects.SocialSkills, Data.Teachers.Tutor, "Sprawdzian", "Praca w zespole i komunikacja"),
        (DayOfWeek.Wednesday, Data.Subjects.It, Data.Teachers.Tutor, "Sprawdzian", "Pętle w COBOLu"),
        (DayOfWeek.Friday, Data.Subjects.Literature, Data.Teachers.Literature, "Kartkówka", "Lalka — znajomość lektury")
    };

    [HttpGet("byPupil")]
    public ApiResponse<ExamPayload[]> GetExamsByPupil([FromQuery] GetExamsByPupilQuery query)
    {
        var schoolYear = Data.Common.GetCurrentSchoolYear();
        var startMonday = Data.Common.GetMonday(schoolYear.YearStart);
        var exams = new List<ExamPayload>();

        for (var weekStart = startMonday; weekStart <= schoolYear.YearEnd; weekStart = weekStart.AddDays(7))
        {
            for (var i = 0; i < WeeklyTemplates.Length; i++)
            {
                var template = WeeklyTemplates[i];
                var offset = ((int)template.Day + 6) % 7;
                var deadlineDate = weekStart.AddDays(offset);

                if (deadlineDate < schoolYear.YearStart || deadlineDate > schoolYear.YearEnd)
                {
                    continue;
                }

                var id = Data.Common.GetScheduleId(deadlineDate, i + 1);
                var created = DateTimeInfo.FromDateTime(deadlineDate.AddDays(-2));
                var deadline = DateTimeInfo.FromDateTime(deadlineDate);

                exams.Add(new ExamPayload
                {
                    Content = template.Content,
                    Creator = template.Teacher,
                    DateCreated = created,
                    DateModify = created,
                    Deadline = deadline,
                    Id = id,
                    Key = Data.Common.CreateDeterministicGuid(1, id).ToString(),
                    PupilId = query.PupilId > 0 ? query.PupilId : 1,
                    Subject = template.Subject,
                    Type = template.Type
                });
            }
        }

        return ApiResponseFactory.Ok(
            ApiResponseFactory.Paginate(exams, query.LastId, query.PageSize),
            ApiResponseFactory.EnvelopeTypeIEnumerable);
    }
}
