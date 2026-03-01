using MongoDB.Driver;
using OfficeSpaceApp.API.Models;
using OfficeSpaceApp.API.Settings;

namespace OfficeSpaceApp.API.Repositories;

public class ContractRepository : MongoRepository<Contract>
{
    public ContractRepository(MongoDbSettings settings) : base(settings, "Contracts") { }

    public async Task<List<Contract>> GetByCustomerAsync(string customerId)
    {
        var filter = Builders<Contract>.Filter.Eq(c => c.CustomerId, customerId);
        return await _collection.Find(filter).ToListAsync();
    }

    public async Task<List<Contract>> GetActiveAsync()
    {
        var filter = Builders<Contract>.Filter.Eq(c => c.Status, ContractStatus.Active);
        return await _collection.Find(filter).ToListAsync();
    }

    public async Task<List<Contract>> GetBySpaceAsync(string spaceId)
    {
        var filter = Builders<Contract>.Filter.Eq(c => c.SpaceId, spaceId);
        return await _collection.Find(filter).ToListAsync();
    }
}
