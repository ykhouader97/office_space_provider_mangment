using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace OfficeSpaceApp.API.Models;

public enum ContractStatus { Active, Expired, Terminated, Pending }

public class Contract
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }

    [BsonRepresentation(BsonType.ObjectId)]
    public string CustomerId { get; set; } = string.Empty;
    public string CustomerName { get; set; } = string.Empty;

    [BsonRepresentation(BsonType.ObjectId)]
    public string SpaceId { get; set; } = string.Empty;
    public string SpaceName { get; set; } = string.Empty;

    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public decimal MonthlyRent { get; set; }
    public decimal DepositAmount { get; set; }
    public bool DepositPaid { get; set; } = false;
    public ContractStatus Status { get; set; } = ContractStatus.Active;
    public string? Notes { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
