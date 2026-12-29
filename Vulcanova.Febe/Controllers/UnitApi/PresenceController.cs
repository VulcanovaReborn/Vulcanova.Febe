using Microsoft.AspNetCore.Mvc;
using Vulcanova.Uonet.Api;
using Vulcanova.Uonet.Api.Presence;

namespace Vulcanova.Febe.Controllers.UnitApi;

[Route("febe/05LO/api/mobile/presence/justification")]
public class PresenceController : Controller
{
    private readonly FebeStore _store;

    public PresenceController(FebeStore store)
    {
        _store = store;
    }

    [HttpPost("lesson")]
    public ActionResult<ApiResponse<JustifyLessonResponse>> JustifyLesson([FromBody] SignedApiPayload payload)
    {
        var request = FebeStore.DeserializeEnvelope<JustifyLessonRequest>(payload);
        if (request == null)
        {
            return BadRequest();
        }

        _store.MarkLessonJustified(request.LessonClassId);

        return ApiResponseFactory.Ok(new JustifyLessonResponse
        {
            Reason = request.Reason,
            LessonClassId = request.LessonClassId,
            PupilId = request.PupilId,
            LoginId = request.LoginId
        }, nameof(JustifyLessonResponse));
    }
}
