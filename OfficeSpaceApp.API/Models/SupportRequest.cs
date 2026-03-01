using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace OfficeSpaceApp.API.Models;

public enum SupportCategory { IT, Cleaning, Maintenance, Security, Other }
public enum SupportStatus { Open, InProgress, Resolved, Closed }
public enum SupportPriority { Low, Medium, High, Urgent }

public class ResolveSupportRequestDto
{
    public string? Resolution { get; set; }
}

public class SupportRequest
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }

    [BsonRepresentation(BsonType.ObjectId)]
    public string CustomerId { get; set; } = string.Empty;
    public string CustomerName { get; set; } = string.Empty;

    public string Title { get; set; } = string.Empty;
    public SupportCategory Category { get; set; }
    public SupportPriority Priority { get; set; } = SupportPriority.Medium;
    public string Description { get; set; } = string.Empty;
    public SupportStatus Status { get; set; } = SupportStatus.Open;
    public string? Resolution { get; set; }
    public DateTime? ResolvedAt { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
