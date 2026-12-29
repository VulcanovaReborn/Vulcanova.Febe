using Vulcanova.Uonet.Api;

namespace Vulcanova.Febe;

public static class ApiResponseFactory
{
    public static ApiResponse<TEnvelope> Ok<TEnvelope>(TEnvelope envelope, string envelopeType)
    {
        var now = DateTimeOffset.UtcNow;

        return new ApiResponse<TEnvelope>
        {
            Envelope = envelope,
            EnvelopeType = envelopeType,
            InResponseTo = null,
            RequestId = Guid.NewGuid().ToString(),
            Status = new Status
            {
                Code = 0,
                Message = "OK"
            },
            Timestamp = now.ToUnixTimeMilliseconds(),
            TimestampFormatted = now.ToString("yyyy-MM-dd HH:mm:ss")
        };
    }

    public static T[] Paginate<T>(IEnumerable<T> items, int lastId, int pageSize) where T : IPaginatedResource
    {
        var filtered = items.Where(x => x.Id > lastId).OrderBy(x => x.Id);
        return (pageSize > 0 ? filtered.Take(pageSize) : filtered).ToArray();
    }

    public const string EnvelopeTypeIEnumerable = "IEnumerable`1";
}
