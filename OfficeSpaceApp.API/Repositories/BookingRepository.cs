using MongoDB.Driver;
using OfficeSpaceApp.API.Models;
using OfficeSpaceApp.API.Settings;

namespace OfficeSpaceApp.API.Repositories;

public class BookingRepository : MongoRepository<Booking>
{
    public BookingRepository(MongoDbSettings settings) : base(settings, "Bookings") { }

    public async Task<List<Booking>> GetBySpaceAsync(string spaceId)
    {
        var filter = Builders<Booking>.Filter.And(
            Builders<Booking>.Filter.Eq(b => b.SpaceId, spaceId),
            Builders<Booking>.Filter.Eq(b => b.Status, BookingStatus.Confirmed)
        );
        return await _collection.Find(filter).ToListAsync();
    }

    public async Task<bool> HasConflictAsync(string spaceId, DateTime start, DateTime end, string? excludeId = null)
    {
        var filter = Builders<Booking>.Filter.And(
            Builders<Booking>.Filter.Eq(b => b.SpaceId, spaceId),
            Builders<Booking>.Filter.Eq(b => b.Status, BookingStatus.Confirmed),
            Builders<Booking>.Filter.Or(
                Builders<Booking>.Filter.And(
                    Builders<Booking>.Filter.Lte(b => b.StartTime, start),
                    Builders<Booking>.Filter.Gt(b => b.EndTime, start)
                ),
                Builders<Booking>.Filter.And(
                    Builders<Booking>.Filter.Lt(b => b.StartTime, end),
                    Builders<Booking>.Filter.Gte(b => b.EndTime, end)
                ),
                Builders<Booking>.Filter.And(
                    Builders<Booking>.Filter.Gte(b => b.StartTime, start),
                    Builders<Booking>.Filter.Lte(b => b.EndTime, end)
                )
            )
        );

        if (excludeId != null)
            filter = Builders<Booking>.Filter.And(
                filter,
                Builders<Booking>.Filter.Ne("_id", MongoDB.Bson.ObjectId.Parse(excludeId))
            );

        return await _collection.CountDocumentsAsync(filter) > 0;
    }

    public async Task<List<Booking>> GetByCustomerAsync(string customerId)
    {
        var filter = Builders<Booking>.Filter.Eq(b => b.CustomerId, customerId);
        return await _collection.Find(filter).SortByDescending(b => b.StartTime).ToListAsync();
    }
}
