using Microsoft.AspNetCore.Mvc;
using Vulcanova.Uonet.Api;
using Vulcanova.Uonet.Api.MessageBox;

namespace Vulcanova.Febe.Controllers.UnitApi;

[Route("febe/05LO/api/mobile/messagebox/message")]
public class MessageController : Controller
{
    private readonly FebeStore _store;

    public MessageController(FebeStore store)
    {
        _store = store;
    }

    [HttpGet("byBox")]
    public ApiResponse<MessagePayload[]> GetMessagesByBox([FromQuery] GetMessagesByMessageBoxQuery query)
    {
        var messages = _store.GetMessages(query.Folder);
        return ApiResponseFactory.Ok(messages, ApiResponseFactory.EnvelopeTypeIEnumerable);
    }

    [HttpPost]
    public ActionResult<ApiResponse<MessagePayload>> SendMessage([FromBody] SignedApiPayload payload)
    {
        var request = FebeStore.DeserializeEnvelope<SendMessageRequest>(payload);
        if (request == null)
        {
            return BadRequest();
        }

        var message = _store.AddSentMessage(request);
        return ApiResponseFactory.Ok(message, nameof(MessagePayload));
    }

    [HttpPost("status")]
    public ActionResult<ApiResponse<bool>> ChangeMessageStatus([FromBody] SignedApiPayload payload)
    {
        var request = FebeStore.DeserializeEnvelope<ChangeMessageStatusRequest>(payload);
        if (request == null)
        {
            return BadRequest();
        }

        var updated = _store.UpdateMessageStatus(request);
        return ApiResponseFactory.Ok(updated, nameof(Boolean));
    }
}
