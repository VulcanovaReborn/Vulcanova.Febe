using Microsoft.AspNetCore.Mvc;
using Vulcanova.Uonet.Api;
using Vulcanova.Uonet.Api.Common.Models;
using Vulcanova.Uonet.Api.Info;

namespace Vulcanova.Febe.Controllers.UnitApi;

[Route("febe/05LO/api/mobile/school/info")]
public class SchoolInfoController : Controller
{
    [HttpGet]
    public ApiResponse<SchoolInfoEntryPayload[]> GetSchoolInfo([FromQuery] GetSchoolInfoQuery query)
    {
        var now = Data.Common.BaseDate.AddHours(8);

        return ApiResponseFactory.Ok(new[]
        {
            new SchoolInfoEntryPayload
            {
                Id = 1,
                UnitId = 1,
                DateCreated = DateTimeInfo.FromDateTime(now),
                Date = DateTimeInfo.FromDateTime(now),
                Availability = 0,
                Topic = "Informacja testowa FEBE",
                Content = "Przykładowa informacja ze szkoły z serwera testowego FEBE."
            }
        }, ApiResponseFactory.EnvelopeTypeIEnumerable);
    }
}
