using MongoDB.Driver;
using OfficeSpaceApp.API.Models;
using OfficeSpaceApp.API.Settings;

namespace OfficeSpaceApp.API.Repositories;

public class InvoiceRepository : MongoRepository<Invoice>
{
    public InvoiceRepository(MongoDbSettings settings) : base(settings, "Invoices") { }

    public async Task<List<Invoice>> GetByCustomerAsync(string customerId)
    {
        var filter = Builders<Invoice>.Filter.Eq(i => i.CustomerId, customerId);
        return await _collection.Find(filter).SortByDescending(i => i.IssueDate).ToListAsync();
    }

    public async Task<List<Invoice>> GetByStatusAsync(InvoiceStatus status)
    {
        var filter = Builders<Invoice>.Filter.Eq(i => i.Status, status);
        return await _collection.Find(filter).SortBy(i => i.DueDate).ToListAsync();
    }

    public async Task<bool> ExistsForContractMonthAsync(string contractId, int month, int year)
    {
        var filter = Builders<Invoice>.Filter.And(
            Builders<Invoice>.Filter.Eq(i => i.ContractId, contractId),
            Builders<Invoice>.Filter.Eq(i => i.BillingMonth, month),
            Builders<Invoice>.Filter.Eq(i => i.BillingYear, year)
        );
        return await _collection.CountDocumentsAsync(filter) > 0;
    }

    public async Task MarkAsPaidAsync(string id)
    {
        var filter = Builders<Invoice>.Filter.Eq("_id", MongoDB.Bson.ObjectId.Parse(id));
        var update = Builders<Invoice>.Update
            .Set(i => i.Status, InvoiceStatus.Paid)
            .Set(i => i.PaidDate, DateTime.UtcNow);
        await _collection.UpdateOneAsync(filter, update);
    }

    public async Task<List<Invoice>> GetByContractAsync(string contractId)
    {
        var filter = Builders<Invoice>.Filter.Eq(i => i.ContractId, contractId);
        return await _collection.Find(filter).SortByDescending(i => i.IssueDate).ToListAsync();
    }
}
