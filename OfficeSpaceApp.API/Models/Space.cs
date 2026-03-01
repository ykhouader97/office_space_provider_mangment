using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace OfficeSpaceApp.API.Models;

public enum SpaceType { Building, Office, Desk, MeetingRoom }
public enum SpaceStatus { Available, Occupied, UnderMaintenance }
public enum PricingUnit { Monthly, Daily, Hourly }

public class Space
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }

    public string Name { get; set; } = string.Empty;
    public SpaceType Type { get; set; }
    public string Building { get; set; } = string.Empty;
    public string? Floor { get; set; }
    public int Capacity { get; set; }
    public decimal PriceMonthly { get; set; }
    public decimal PriceDaily { get; set; }
    public decimal PriceHourly { get; set; }
    public SpaceStatus Status { get; set; } = SpaceStatus.Available;
    public string? Description { get; set; }
    public string? Amenities { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
