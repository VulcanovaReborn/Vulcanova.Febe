using Microsoft.AspNetCore.Mvc;
using Vulcanova.Uonet.Api;
using Vulcanova.Uonet.Api.Common.Models;
using Vulcanova.Uonet.Api.Notes;

namespace Vulcanova.Febe.Controllers.UnitApi;

[Route("febe/05LO/api/mobile/note")]
public class NotesController : Controller
{
    [HttpGet("byPupil")]
    public ApiResponse<NotesPayload[]> GetNotesByPupil([FromQuery] GetNotesByPupilQuery query)
    {
        var date = DateTimeInfo.FromDateTime(Data.Common.BaseDate.AddDays(-2));

        var notes = new[]
        {
            new NotesPayload
            {
                Category = new Category
                {
                    DefaultPoints = null,
                    Id = 1,
                    Name = "Reprezentowanie szkoły",
                    Type = null
                },
                Content = "Reprezentowanie szkoły w COBOLowym hackathonie",
                Creator = Data.Teachers.Tutor,
                DateModify = date,
                DateValid = date,
                Id = 1,
                IdPupil = 1,
                Key = Guid.Parse("7ff5ad18-5e09-48ce-9703-3c179d479988"),
                Points = null,
                Positive = true
            }
        };

        return ApiResponseFactory.Ok(
            ApiResponseFactory.Paginate(notes, query.LastId, query.PageSize),
            ApiResponseFactory.EnvelopeTypeIEnumerable);
    }
}
