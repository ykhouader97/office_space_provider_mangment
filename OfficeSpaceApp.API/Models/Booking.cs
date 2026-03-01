using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace OfficeSpaceApp.API.Models;

public enum BookingStatus { Confirmed, Cancelled, Pending }

public class Booking
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }

    [BsonRepresentation(BsonType.ObjectId)]
    public string SpaceId { get; set; } = string.Empty;
    public string SpaceName { get; set; } = string.Empty;

    [BsonRepresentation(BsonType.ObjectId)]
    public string CustomerId { get; set; } = string.Empty;
    public string CustomerName { get; set; } = string.Empty;

    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
    public string Purpose { get; set; } = string.Empty;
    public int AttendeesCount { get; set; }
    public BookingStatus Status { get; set; } = BookingStatus.Confirmed;
    public string? Notes { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
