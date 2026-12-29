using System.Collections.Concurrent;
using System.Text.Json;
using Vulcanova.Uonet.Api;
using Vulcanova.Uonet.Api.Common.Models;
using Vulcanova.Uonet.Api.Lessons;
using Vulcanova.Uonet.Api.MessageBox;

namespace Vulcanova.Febe;

public class FebeStore
{
    private static readonly JsonSerializerOptions SerializerOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    private readonly ConcurrentDictionary<int, JustificationStatus> _justifiedLessons = new();
    private readonly ConcurrentDictionary<Guid, StoredMessage> _messages = new();

    public FebeStore()
    {
        var initialId = Guid.Parse("45393c7f-5a3b-4d99-9356-6902c2a3bd0a");
        var initialThreadKey = Guid.Parse("e6268239-d86f-4b05-8ecb-c1d8adc69092");

        _messages[initialId] = new StoredMessage(
            new MessagePayload
            {
                Attachments = new List<Attachment>(),
                Content = "Lorem ipsum dolor sit amet, consectetur adipiscing elit. Phasellus luctus eget mauris quis imperdiet. Sed sed ex felis. Proin suscipit erat non nisi maximus pretium. Praesent in enim in augue iaculis fringilla tempor nec nunc.",
                DateRead = null,
                DateSent = DateTimeInfo.FromDateTime(Data.Common.BaseDate.AddHours(10)),
                GlobalKey = initialThreadKey,
                Id = initialId,
                Importance = 0,
                Receiver = new List<Correspondent>
                {
                    new()
                    {
                        Extras = null,
                        GlobalKey = Data.Common.DefaultMessageBoxKey,
                        HasRead = null,
                        Name = "Kowalski Jan - U - (05LO)"
                    }
                },
                Sender = new Correspondent
                {
                    Extras = null,
                    GlobalKey = Guid.Parse("3a0ddb11-583a-4330-9f16-4a9dc9df7b1f"),
                    HasRead = null,
                    Name = "System"
                },
                Status = 1,
                Subject = "Lorem ipsum",
                ThreadKey = initialThreadKey
            },
            MessageBoxFolder.Received);
    }

    public static T? DeserializeEnvelope<T>(SignedApiPayload payload)
    {
        if (payload.Envelope is JsonElement element)
        {
            return element.Deserialize<T>(SerializerOptions);
        }

        if (payload.Envelope is T typed)
        {
            return typed;
        }

        return default;
    }

    public MessagePayload[] GetMessages(MessageBoxFolder folder)
        => _messages.Values
            .Where(x => x.Folder == folder)
            .Select(x => x.Message)
            .OrderByDescending(x => x.DateSent.Timestamp)
            .ToArray();

    public MessagePayload AddSentMessage(SendMessageRequest request)
    {
        var message = new MessagePayload
        {
            Id = request.Id == Guid.Empty ? Guid.NewGuid() : request.Id,
            GlobalKey = request.GlobalKey == Guid.Empty ? Guid.NewGuid() : request.GlobalKey,
            ThreadKey = request.ThreadKey == Guid.Empty ? Guid.NewGuid() : request.ThreadKey,
            Subject = request.Subject,
            Content = request.Content,
            DateSent = request.DateSent ?? DateTimeInfo.FromDateTime(DateTime.Now),
            DateRead = request.DateRead,
            Status = request.Status,
            Sender = new Correspondent
            {
                GlobalKey = request.Sender?.GlobalKey ?? Data.Common.DefaultMessageBoxKey,
                Name = request.Sender?.Name ?? "Kowalski Jan - U - (05LO)",
                HasRead = request.Sender?.HasRead
            },
            Receiver = request.Receiver?
                .Select(r => new Correspondent
                {
                    GlobalKey = r.GlobalKey,
                    Name = r.Name ?? "Problem Tomasz - P - (05LO)",
                    HasRead = r.HasRead
                })
                .ToList() ?? new List<Correspondent>(),
            Attachments = request.Attachments ?? new List<Attachment>(),
            Importance = 0
        };

        _messages[message.Id] = new StoredMessage(message, MessageBoxFolder.Sent);
        return message;
    }

    public bool UpdateMessageStatus(ChangeMessageStatusRequest request)
    {
        var entry = _messages.Values.FirstOrDefault(x =>
            x.Message.Id == request.MessageKey || x.Message.GlobalKey == request.MessageKey);

        if (entry == null)
        {
            return false;
        }

        switch (request.Status)
        {
            case ChangeMessageStatusRequest.SetMessageStatus.Read:
                entry.Message.DateRead = DateTimeInfo.FromDateTime(DateTime.Now);
                break;
            case ChangeMessageStatusRequest.SetMessageStatus.Trash:
                _messages[entry.Message.Id] = entry with { Folder = MessageBoxFolder.Deleted };
                break;
        }

        return true;
    }

    public void MarkLessonJustified(int lessonClassId)
    {
        _justifiedLessons[lessonClassId] = JustificationStatus.Requested;
    }

    public JustificationStatus? GetLessonJustificationStatus(int lessonClassId)
        => _justifiedLessons.TryGetValue(lessonClassId, out var status) ? status : null;

    private sealed record StoredMessage(MessagePayload Message, MessageBoxFolder Folder);
}
