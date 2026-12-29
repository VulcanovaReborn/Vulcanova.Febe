using Microsoft.AspNetCore.Mvc;
using Vulcanova.Uonet.Api;
using Vulcanova.Uonet.Api.Common.Models;
using Vulcanova.Uonet.Api.Schedule;

namespace Vulcanova.Febe.Controllers.UnitApi;

[Route("febe/05LO/api/mobile/schedule/changes")]
public class ScheduleChangesController : Controller
{
    [HttpGet("byPupil")]
    public ApiResponse<ScheduleChangeEntryPayload[]> GetScheduleChangesEntriesByPupil(
        [FromQuery] GetScheduleChangesEntriesByPupilQuery query)
    {
        var referenceDate = Data.Common.BaseDate;
        var start = query.DateFrom == default ? referenceDate : query.DateFrom.Date;
        var end = query.DateTo == default ? referenceDate.AddDays(7) : query.DateTo.Date;

        var changeDate = referenceDate >= start && referenceDate <= end
            ? referenceDate
            : Data.Common.GetWeekdayOrNext(start);

        if (changeDate > end)
        {
            return ApiResponseFactory.Ok(Array.Empty<ScheduleChangeEntryPayload>(),
                ApiResponseFactory.EnvelopeTypeIEnumerable);
        }

        var changeDateInfo = DateTimeInfo.FromDateTime(changeDate);
        var modifiedAt = DateTimeInfo.FromDateTime(Data.Common.BaseDate.AddHours(7).AddMinutes(30));

        var items = new[]
        {
            new ScheduleChangeEntryPayload
            {
                Change = new Change
                {
                    Id = 1,
                    IsMerge = false,
                    Separation = false,
                    Type = ChangeType.Exemption
                },
                ChangeDate = modifiedAt,
                Clazz = Data.Common.Class,
                Distribution = null,
                Event = null,
                Id = Data.Common.GetScheduleId(changeDate, 1),
                LessonDate = changeDateInfo,
                Note = "Odwołane (dane testowe FEBE)",
                Reason = "Nieobecność nauczyciela",
                Room = null,
                ScheduleId = Data.Common.GetScheduleId(changeDate, 1),
                Subject = null,
                TeacherPrimary = null,
                TeacherSecondary = null,
                TimeSlot = Data.Common.GetTimeSlot(1),
                UnitId = 1
            },
            new ScheduleChangeEntryPayload
            {
                Change = new Change
                {
                    Id = 2,
                    IsMerge = false,
                    Separation = false,
                    Type = ChangeType.Substitution
                },
                ChangeDate = modifiedAt,
                Clazz = Data.Common.Class,
                Distribution = null,
                Event = null,
                Id = Data.Common.GetScheduleId(changeDate, 2),
                LessonDate = changeDateInfo,
                Note = "Zastępstwo (dane testowe FEBE)",
                Reason = null,
                Room = new Room
                {
                    Code = "12",
                    Id = 2
                },
                ScheduleId = Data.Common.GetScheduleId(changeDate, 2),
                Subject = Data.Subjects.Literature,
                TeacherPrimary = Data.Teachers.Literature,
                TeacherSecondary = null,
                TimeSlot = Data.Common.GetTimeSlot(2),
                UnitId = 1
            }
        };

        var filtered = items.Where(x => x.Id > query.LastId).OrderBy(x => x.Id);
        var page = (query.PageSize > 0 ? filtered.Take(query.PageSize) : filtered).ToArray();

        return ApiResponseFactory.Ok(page, ApiResponseFactory.EnvelopeTypeIEnumerable);
    }
}
