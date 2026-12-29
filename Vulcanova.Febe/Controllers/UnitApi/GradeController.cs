using Microsoft.AspNetCore.Mvc;
using Vulcanova.Uonet.Api;
using Vulcanova.Uonet.Api.Common.Models;
using Vulcanova.Uonet.Api.Grades;

namespace Vulcanova.Febe.Controllers.UnitApi;

[Route("febe/05LO/api/mobile/grade")]
public class GradeController : Controller
{
    [HttpGet("byPupil")]
    public ApiResponse<GradePayload[]> GetGradesByPupil([FromQuery] GetGradesByPupilQuery query)
    {
        var periodId = query.PeriodId > 0 ? query.PeriodId : Data.Common.GetCurrentSchoolYear().CurrentPeriodId;
        var baseId = periodId * 100;
        var modifiedAt = DateTimeInfo.FromDateTime(new DateTime(2026, 9, 7));

        var grades = new[]
        {
            new GradePayload
            {
                Column = new Column
                {
                    Category = new Category
                    {
                        Code = "akt",
                        Id = 1,
                        Name = "Aktywność"
                    },
                    Code = "a",
                    Color = 0,
                    Group = "1",
                    Id = baseId + 1,
                    Key = Guid.Parse("5e4f59ce-8e77-4a22-a584-e76812089b5f"),
                    Name = "Aktywność",
                    Number = 1,
                    PeriodId = periodId,
                    Subject = Data.Subjects.Literature,
                    Weight = 1.0m
                },
                Comment = "",
                Content = "6",
                ContentRaw = "6",
                Creator = Data.Teachers.Literature,
                DateCreated = modifiedAt,
                DateModify = modifiedAt,
                Denominator = null,
                Id = baseId + 1,
                Key = Guid.Parse("5141cbef-d5da-42a1-a7e4-a116e299c878"),
                Modifier = null,
                Numerator = null,
                PupilId = 1,
                Value = 6.0m
            },
            new GradePayload
            {
                Column = new Column
                {
                    Category = new Category
                    {
                        Code = "proj",
                        Id = 2,
                        Name = "Projekt"
                    },
                    Code = "p",
                    Color = 0,
                    Group = "1",
                    Id = baseId + 2,
                    Key = Guid.Parse("9a4c1e8b-3d72-4a6f-8b50-1c7e4f2a9d63"),
                    Name = "Projekt zespołowy",
                    Number = 1,
                    PeriodId = periodId,
                    Subject = Data.Subjects.SocialSkills,
                    Weight = 2.0m
                },
                Comment = "",
                Content = "5",
                ContentRaw = "5",
                Creator = Data.Teachers.Tutor,
                DateCreated = modifiedAt,
                DateModify = modifiedAt,
                Denominator = null,
                Id = baseId + 2,
                Key = Guid.Parse("7d9a3e2c-4b81-4f5a-9c1e-2f6b8d4a7e31"),
                Modifier = null,
                Numerator = null,
                PupilId = 1,
                Value = 5.0m
            }
        };

        return ApiResponseFactory.Ok(
            ApiResponseFactory.Paginate(grades, query.LastId, query.PageSize),
            ApiResponseFactory.EnvelopeTypeIEnumerable);
    }

    [HttpGet("average/byPupil")]
    public ApiResponse<AverageGradePayload[]> GetAverageGradesByPupil([FromQuery] GetAverageGradesByPupilQuery query)
    {
        var periodId = query.PeriodId > 0 ? query.PeriodId : Data.Common.GetCurrentSchoolYear().CurrentPeriodId;

        var averages = new[]
        {
            new AverageGradePayload
            {
                Id = periodId * 100 + 1,
                PeriodId = periodId,
                PupilId = 1,
                Subject = Data.Subjects.Literature,
                Average = "3,33",
                Points = null
            },
            new AverageGradePayload
            {
                Id = periodId * 100 + 2,
                PeriodId = periodId,
                PupilId = 1,
                Subject = Data.Subjects.SocialSkills,
                Average = "5,00",
                Points = null
            }
        };

        return ApiResponseFactory.Ok(
            ApiResponseFactory.Paginate(averages, query.LastId, query.PageSize),
            ApiResponseFactory.EnvelopeTypeIEnumerable);
    }

    [HttpGet("behaviour/byPupil")]
    public ApiResponse<GradePayload[]> GetBehaviourGradeByPupil([FromQuery] GetBehaviourGradesByPupilQuery query)
    {
        return ApiResponseFactory.Ok(Array.Empty<GradePayload>(),
            ApiResponseFactory.EnvelopeTypeIEnumerable);
    }

    [HttpGet("summary/byPupil")]
    public ApiResponse<GradesSummaryEntryPayload[]> GetGradesSummaryByPupil(
        [FromQuery] GetGradesSummaryByPupilQuery query)
    {
        var periodId = query.PeriodId > 0 ? query.PeriodId : Data.Common.GetCurrentSchoolYear().CurrentPeriodId;

        var summaries = new[]
        {
            new GradesSummaryEntryPayload
            {
                DateModify = DateTimeInfo.FromDateTime(new DateTime(2026, 9, 7)),
                Entry1 = "3",
                Entry2 = null,
                Entry3 = null,
                Id = periodId * 100 + 1,
                PeriodId = periodId,
                PupilId = 1,
                Subject = Data.Subjects.Literature
            },
            new GradesSummaryEntryPayload
            {
                DateModify = DateTimeInfo.FromDateTime(new DateTime(2026, 9, 7)),
                Entry1 = "5",
                Entry2 = null,
                Entry3 = null,
                Id = periodId * 100 + 2,
                PeriodId = periodId,
                PupilId = 1,
                Subject = Data.Subjects.SocialSkills
            }
        };

        var filtered = summaries.Where(x => x.Id > query.LastId).OrderBy(x => x.Id);
        var page = (query.PageSize > 0 ? filtered.Take(query.PageSize) : filtered).ToArray();

        return ApiResponseFactory.Ok(page, ApiResponseFactory.EnvelopeTypeIEnumerable);
    }
}
