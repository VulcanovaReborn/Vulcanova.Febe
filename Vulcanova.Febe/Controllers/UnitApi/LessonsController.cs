using Microsoft.AspNetCore.Mvc;
using Vulcanova.Uonet.Api;
using Vulcanova.Uonet.Api.Common.Models;
using Vulcanova.Uonet.Api.Lessons;

namespace Vulcanova.Febe.Controllers.UnitApi;

[Route("febe/05LO/api/mobile/lesson")]
public class LessonsController : Controller
{
    private readonly FebeStore _store;

    public LessonsController(FebeStore store)
    {
        _store = store;
    }

    [HttpGet("byPupil")]
    public ApiResponse<LessonPayload[]> GetLessonsByPupil([FromQuery] GetLessonsByPupilQuery query)
    {
        var referenceDate = Data.Common.BaseDate;
        var start = query.DateFrom == default ? referenceDate : query.DateFrom.Date;
        var end = query.DateTo == default ? referenceDate : query.DateTo.Date;

        var targetDay = referenceDate >= start && referenceDate <= end
            ? referenceDate
            : Data.Common.GetWeekdayOrNext(start);

        if (targetDay > end)
        {
            return ApiResponseFactory.Ok(Array.Empty<LessonPayload>(),
                ApiResponseFactory.EnvelopeTypeIEnumerable);
        }

        var lessons = new[]
        {
            CreateLesson(targetDay, 1, Data.Subjects.It, Data.Teachers.Tutor, "Wprowadzenie do testowania", new PresenceType
            {
                Id = 1,
                CategoryId = 1,
                CategoryName = "Obecność",
                Name = "Obecność",
                Symbol = "•",
                Position = 1,
                Presence = true
            }),
            CreateLesson(targetDay, 2, Data.Subjects.Literature, Data.Teachers.Literature, "Omówienie Lalki", new PresenceType
            {
                Id = 2,
                CategoryId = 2,
                CategoryName = "Nieobecność nieusprawiedliwiona",
                Name = "Nieobecność nieusprawiedliwiona",
                Symbol = "-",
                Position = 2,
                Absence = true
            }),
            CreateLesson(targetDay, 3, Data.Subjects.It, Data.Teachers.Tutor, "Algorytmy sortowania", new PresenceType
            {
                Id = 3,
                CategoryId = 3,
                CategoryName = "Spóźnienie",
                Name = "Spóźnienie",
                Symbol = "s",
                Position = 3,
                Late = true
            }),
            CreateLesson(targetDay, 4, Data.Subjects.Literature, Data.Teachers.Literature, "Rozprawka problemowa", new PresenceType
            {
                Id = 4,
                CategoryId = 4,
                CategoryName = "Nieobecność usprawiedliwiona",
                Name = "Nieobecność usprawiedliwiona",
                Symbol = "u",
                Position = 4,
                AbsenceJustified = true
            }),
            CreateLesson(targetDay, 5, Data.Subjects.SocialSkills, Data.Teachers.Tutor, "Komunikacja w zespole", new PresenceType
            {
                Id = 1,
                CategoryId = 1,
                CategoryName = "Obecność",
                Name = "Obecność",
                Symbol = "•",
                Position = 1,
                Presence = true
            })
        };

        return ApiResponseFactory.Ok(
            ApiResponseFactory.Paginate(lessons, query.LastId, query.PageSize),
            ApiResponseFactory.EnvelopeTypeIEnumerable);
    }

    private LessonPayload CreateLesson(
        DateTime day,
        int lessonNo,
        Subject subject,
        Teacher teacher,
        string topic,
        PresenceType presenceType)
    {
        var id = Data.Common.GetScheduleId(day, lessonNo);
        var dayInfo = DateTimeInfo.FromDateTime(day);

        return new LessonPayload
        {
            CalculatePresence = true,
            Clazz = Data.Common.Class,
            Collection = new List<object>(),
            DateModify = dayInfo,
            Day = dayInfo,
            GlobalKey = $"febe-lesson-{id}",
            Id = id,
            JustificationStatus = _store.GetLessonJustificationStatus(id),
            LessonClassGlobalKey = $"febe-lesson-class-{id}",
            LessonClassId = id,
            LessonId = id,
            LessonNumber = lessonNo,
            PresenceType = presenceType,
            Subject = subject,
            TeacherPrimary = teacher,
            TimeSlot = Data.Common.GetTimeSlot(lessonNo),
            Topic = topic,
            Visible = true
        };
    }
}
