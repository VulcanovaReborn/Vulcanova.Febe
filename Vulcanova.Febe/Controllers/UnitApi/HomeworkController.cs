using Microsoft.AspNetCore.Mvc;
using Vulcanova.Uonet.Api;
using Vulcanova.Uonet.Api.Common.Models;
using Vulcanova.Uonet.Api.Homework;

namespace Vulcanova.Febe.Controllers.UnitApi;

[Route("febe/05LO/api/mobile/homework")]
public class HomeworkController : Controller
{
    private static readonly (DayOfWeek Day, Subject Subject, Teacher Teacher, string Content, bool WithAttachment)[] WeeklyTemplates =
    {
        (DayOfWeek.Tuesday, Data.Subjects.Literature, Data.Teachers.Literature, "Lalka — rozprawka", true),
        (DayOfWeek.Wednesday, Data.Subjects.SocialSkills, Data.Teachers.Tutor, "Przygotowanie prezentacji zespołowej", false),
        (DayOfWeek.Thursday, Data.Subjects.It, Data.Teachers.Tutor, "Zadanie z pętli w COBOLu", false)
    };

    [HttpGet("byPupil")]
    public ApiResponse<HomeworkPayload[]> GetHomeworkByPupil([FromQuery] GetHomeworkByPupilQuery query)
    {
        var schoolYear = Data.Common.GetCurrentSchoolYear();
        var (rangeStart, rangeEnd) = query.PeriodId switch
        {
            1 => (schoolYear.YearStart, schoolYear.FirstPeriodEnd),
            2 => (schoolYear.SecondPeriodStart, schoolYear.YearEnd),
            _ => (schoolYear.YearStart, schoolYear.YearEnd)
        };

        var startMonday = Data.Common.GetMonday(rangeStart);
        var homeworks = new List<HomeworkPayload>();
        var pupilId = query.PupilId > 0 ? query.PupilId : 1;

        for (var weekStart = startMonday; weekStart <= rangeEnd; weekStart = weekStart.AddDays(7))
        {
            for (var i = 0; i < WeeklyTemplates.Length; i++)
            {
                var template = WeeklyTemplates[i];
                var offset = ((int)template.Day + 6) % 7;
                var deadlineDate = weekStart.AddDays(offset);

                if (deadlineDate < rangeStart || deadlineDate > rangeEnd)
                {
                    continue;
                }

                var id = Data.Common.GetScheduleId(deadlineDate, i + 1);
                var created = DateTimeInfo.FromDateTime(deadlineDate.AddDays(-2));
                var deadline = DateTimeInfo.FromDateTime(deadlineDate);

                homeworks.Add(new HomeworkPayload
                {
                    AnswerDate = null,
                    AnswerDeadline = deadline,
                    Attachments = template.WithAttachment
                        ? new List<Attachment>
                        {
                            new() { Link = "https://vulcanova.github.io/", Name = "Materiały.pdf" }
                        }
                        : new List<Attachment>(),
                    Content = template.Content,
                    Creator = template.Teacher,
                    Date = created,
                    DateCreated = created,
                    Deadline = deadline,
                    Id = id,
                    IdHomework = id,
                    IdPupil = pupilId,
                    IsAnswerRequired = false,
                    Key = Data.Common.CreateDeterministicGuid(2, id),
                    Subject = template.Subject
                });
            }
        }

        return ApiResponseFactory.Ok(
            ApiResponseFactory.Paginate(homeworks, query.LastId, query.PageSize),
            ApiResponseFactory.EnvelopeTypeIEnumerable);
    }
}
