using MongoDB.Driver;
using OfficeSpaceApp.API.Models;
using OfficeSpaceApp.API.Settings;

namespace OfficeSpaceApp.API.Repositories;

public class CustomerRepository : MongoRepository<Customer>
{
    public CustomerRepository(MongoDbSettings settings) : base(settings, "Customers") { }

    public async Task<List<Customer>> GetActiveAsync()
    {
        var filter = Builders<Customer>.Filter.Eq(c => c.IsActive, true);
        return await _collection.Find(filter).ToListAsync();
    }
}

public class SupportRequestRepository : MongoRepository<SupportRequest>
{
    public SupportRequestRepository(MongoDbSettings settings) : base(settings, "SupportRequests") { }

    public async Task<List<SupportRequest>> GetByStatusAsync(SupportStatus status)
    {
        var filter = Builders<SupportRequest>.Filter.Eq(s => s.Status, status);
        return await _collection.Find(filter).SortByDescending(s => s.CreatedAt).ToListAsync();
    }

    public async Task<List<SupportRequest>> GetByCustomerAsync(string customerId)
    {
        var filter = Builders<SupportRequest>.Filter.Eq(s => s.CustomerId, customerId);
        return await _collection.Find(filter).SortByDescending(s => s.CreatedAt).ToListAsync();
    }
}
