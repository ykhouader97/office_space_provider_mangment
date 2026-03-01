using MongoDB.Driver;
using OfficeSpaceApp.API.Models;
using OfficeSpaceApp.API.Settings;

namespace OfficeSpaceApp.API.Repositories;

public class SpaceRepository : MongoRepository<Space>
{
    public SpaceRepository(MongoDbSettings settings) : base(settings, "Spaces") { }

    public async Task<List<Space>> GetByStatusAsync(SpaceStatus status)
    {
        var filter = Builders<Space>.Filter.Eq(s => s.Status, status);
        return await _collection.Find(filter).ToListAsync();
    }

    public async Task<List<Space>> GetByTypeAsync(SpaceType type)
    {
        var filter = Builders<Space>.Filter.Eq(s => s.Type, type);
        return await _collection.Find(filter).ToListAsync();
    }

    public async Task UpdateStatusAsync(string id, SpaceStatus status)
    {
        var filter = Builders<Space>.Filter.Eq("_id", MongoDB.Bson.ObjectId.Parse(id));
        var update = Builders<Space>.Update.Set(s => s.Status, status);
        await _collection.UpdateOneAsync(filter, update);
    }
}
