using Microsoft.AspNetCore.Mvc;
using Vulcanova.Uonet.Api;
using Vulcanova.Uonet.Api.Common.Models;
using Vulcanova.Uonet.Api.Schedule;

namespace Vulcanova.Febe.Controllers.UnitApi;

[Route("febe/05LO/api/mobile/schedule")]
public class ScheduleController : Controller
{
    private const int MaxRangeDays = 366;

    [HttpGet("byPupil")]
    public ApiResponse<ScheduleEntryPayload[]> GetScheduleEntriesByPupil(
        [FromQuery] GetScheduleEntriesByPupilQuery query)
    {
        var baseDate = Data.Common.BaseDate;
        var start = (query.DateFrom == default ? baseDate.AddDays(-(int)baseDate.DayOfWeek + 1) : query.DateFrom).Date;
        var end = (query.DateTo == default ? start.AddDays(6) : query.DateTo).Date;

        if (end < start)
        {
            end = start;
        }

        if ((end - start).TotalDays > MaxRangeDays)
        {
            end = start.AddDays(MaxRangeDays);
        }

        var entries = new List<ScheduleEntryPayload>();

        for (var date = start; date <= end; date = date.AddDays(1))
        {
            if (date.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday)
            {
                continue;
            }

            for (var lessonNo = 1; lessonNo <= 5; lessonNo++)
            {
                var (subject, teacher, room) = ((lessonNo + (int)date.DayOfWeek) % 3) switch
                {
                    0 => (Data.Subjects.Literature, Data.Teachers.Literature, new Room { Code = "12", Id = 2 }),
                    1 => (Data.Subjects.It, Data.Teachers.Tutor, new Room { Code = "33", Id = 1 }),
                    _ => (Data.Subjects.SocialSkills, Data.Teachers.Tutor, new Room { Code = "24", Id = 3 })
                };

                entries.Add(new ScheduleEntryPayload
                {
                    Change = null,
                    Clazz = Data.Common.Class,
                    Date = DateTimeInfo.FromDateTime(date),
                    Distribution = null,
                    Event = null,
                    Id = Data.Common.GetScheduleId(date, lessonNo),
                    MergeChangeId = null,
                    PupilAlias = null,
                    Room = room,
                    Subject = subject,
                    TeacherPrimary = teacher,
                    TeacherSecondary = null,
                    TimeSlot = Data.Common.GetTimeSlot(lessonNo),
                    Visible = true
                });
            }
        }

        var filtered = entries.Where(e => e.Id > query.LastId).OrderBy(e => e.Id);
        var page = (query.PageSize > 0 ? filtered.Take(query.PageSize) : filtered).ToArray();

        return ApiResponseFactory.Ok(page, ApiResponseFactory.EnvelopeTypeIEnumerable);
    }
}
