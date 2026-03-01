using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;


namespace OfficeSpaceApp.Web.Services;

// ─── Shared DTOs ───────────────────────────────────────────────────────────

public enum SpaceType { Building, Office, Desk, MeetingRoom }
public enum SpaceStatus { Available, Occupied, UnderMaintenance }
public enum ContractStatus { Active, Expired, Terminated, Pending }
public enum InvoiceStatus { Unpaid, Paid, Overdue }
public enum BookingStatus { Confirmed, Cancelled, Pending }
public enum SupportCategory { IT, Cleaning, Maintenance, Security, Other }
public enum SupportStatus { Open, InProgress, Resolved, Closed }
public enum SupportPriority { Low, Medium, High, Urgent }

public record Space(
    string? Id, string Name, SpaceType Type, string Building,
    string? Floor, int Capacity, decimal PriceMonthly, decimal PriceDaily,
    decimal PriceHourly, SpaceStatus Status, string? Description, string? Amenities, DateTime CreatedAt);

public record Customer(
    string? Id, string CompanyName, string ContactName, string ContactEmail,
    string ContactPhone, string? Address, string? TaxId, string? Notes,
    bool IsActive, DateTime CreatedAt);

public record Contract(
    string? Id, string CustomerId, string CustomerName, string SpaceId, string SpaceName,
    DateTime StartDate, DateTime EndDate, decimal MonthlyRent, decimal DepositAmount,
    bool DepositPaid, ContractStatus Status, string? Notes, DateTime CreatedAt);

public record Invoice(
    string? Id, string InvoiceNumber, string ContractId, string CustomerId,
    string CustomerName, string SpaceName, int BillingMonth, int BillingYear,
    decimal Amount, DateTime IssueDate, DateTime DueDate, InvoiceStatus Status,
    DateTime? PaidDate, string? Notes, DateTime CreatedAt);

public record Booking(
    string? Id, string SpaceId, string SpaceName, string CustomerId, string CustomerName,
    DateTime StartTime, DateTime EndTime, string Purpose, int AttendeesCount,
    BookingStatus Status, string? Notes, DateTime CreatedAt);

public record SupportRequest(
    string? Id, string CustomerId, string CustomerName, string Title,
    SupportCategory Category, SupportPriority Priority, string Description,
    SupportStatus Status, string? Resolution, DateTime? ResolvedAt, DateTime CreatedAt);

// ─── Base service ───────────────────────────────────────────────────────────

public abstract class ApiServiceBase
{
    protected readonly HttpClient _http;
    protected static readonly JsonSerializerOptions _json = new()
    {
        Converters = { new JsonStringEnumConverter() },
        PropertyNameCaseInsensitive = true
    };

    protected ApiServiceBase(IHttpClientFactory factory) =>
        _http = factory.CreateClient("OfficeSpaceAPI");
}

// ─── Space API Service ──────────────────────────────────────────────────────

public class SpaceApiService : ApiServiceBase
{
    public SpaceApiService(IHttpClientFactory f) : base(f) { }
    public Task<List<Space>?> GetAllAsync() => _http.GetFromJsonAsync<List<Space>>("api/spaces", _json);
    public Task<Space?> GetByIdAsync(string id) => _http.GetFromJsonAsync<Space>($"api/spaces/{id}", _json);
    public Task<List<Space>?> GetAvailableAsync() => _http.GetFromJsonAsync<List<Space>>("api/spaces/available", _json);
    public async Task<Space?> CreateAsync(Space space)
    {
        var res = await _http.PostAsJsonAsync("api/spaces", space, _json);
        return await res.Content.ReadFromJsonAsync<Space>(_json);
    }
    public Task UpdateAsync(string id, Space space) => _http.PutAsJsonAsync($"api/spaces/{id}", space, _json);
    public Task DeleteAsync(string id) => _http.DeleteAsync($"api/spaces/{id}");
}

// ─── Customer API Service ──────────────────────────────────────────────────

public class CustomerApiService : ApiServiceBase
{
    public CustomerApiService(IHttpClientFactory f) : base(f) { }
    public Task<List<Customer>?> GetAllAsync() => _http.GetFromJsonAsync<List<Customer>>("api/customers", _json);
    public Task<Customer?> GetByIdAsync(string id) => _http.GetFromJsonAsync<Customer>($"api/customers/{id}", _json);
    public async Task<Customer?> CreateAsync(Customer customer)
    {
        var res = await _http.PostAsJsonAsync("api/customers", customer, _json);
        return await res.Content.ReadFromJsonAsync<Customer>(_json);
    }
    public Task UpdateAsync(string id, Customer customer) => _http.PutAsJsonAsync($"api/customers/{id}", customer, _json);
    public Task DeleteAsync(string id) => _http.DeleteAsync($"api/customers/{id}");
}

// ─── Contract API Service ──────────────────────────────────────────────────

public class ContractApiService : ApiServiceBase
{
    public ContractApiService(IHttpClientFactory f) : base(f) { }
    public Task<List<Contract>?> GetAllAsync() => _http.GetFromJsonAsync<List<Contract>>("api/contracts", _json);
    public Task<List<Contract>?> GetActiveAsync() => _http.GetFromJsonAsync<List<Contract>>("api/contracts/active", _json);
    public Task<Contract?> GetByIdAsync(string id) => _http.GetFromJsonAsync<Contract>($"api/contracts/{id}", _json);
    public async Task<Contract?> CreateAsync(Contract contract)
    {
        var res = await _http.PostAsJsonAsync("api/contracts", contract, _json);
        return await res.Content.ReadFromJsonAsync<Contract>(_json);
    }
    public Task UpdateAsync(string id, Contract contract) => _http.PutAsJsonAsync($"api/contracts/{id}", contract, _json);
    public Task TerminateAsync(string id) => _http.PatchAsJsonAsync($"api/contracts/{id}/terminate", new { }, _json);
    public Task DeleteAsync(string id) => _http.DeleteAsync($"api/contracts/{id}");
}

// ─── Invoice API Service ──────────────────────────────────────────────────

public class InvoiceApiService : ApiServiceBase
{
    public InvoiceApiService(IHttpClientFactory f) : base(f) { }
    public Task<List<Invoice>?> GetAllAsync() => _http.GetFromJsonAsync<List<Invoice>>("api/invoices", _json);
    public Task<Invoice?> GetByIdAsync(string id) => _http.GetFromJsonAsync<Invoice>($"api/invoices/{id}", _json);
    public Task<List<Invoice>?> GetUnpaidAsync() => _http.GetFromJsonAsync<List<Invoice>>("api/invoices/unpaid", _json);
    public async Task<Invoice?> CreateAsync(Invoice invoice)
    {
        var res = await _http.PostAsJsonAsync("api/invoices", invoice, _json);
        return await res.Content.ReadFromJsonAsync<Invoice>(_json);
    }
    public Task<List<Invoice>?> GenerateMonthlyAsync(int month, int year) =>
        _http.GetFromJsonAsync<List<Invoice>>($"api/invoices/generate-monthly?month={month}&year={year}", _json);
    // Using POST for generate
    public async Task<List<Invoice>?> GenerateMonthlyPostAsync(int month, int year)
    {
        var res = await _http.PostAsJsonAsync($"api/invoices/generate-monthly?month={month}&year={year}", new { }, _json);
        return await res.Content.ReadFromJsonAsync<List<Invoice>>(_json);
    }
    public Task MarkAsPaidAsync(string id) => _http.PatchAsJsonAsync($"api/invoices/{id}/pay", new { }, _json);
    public Task DeleteAsync(string id) => _http.DeleteAsync($"api/invoices/{id}");
}

// ─── Booking API Service ──────────────────────────────────────────────────

public class BookingApiService : ApiServiceBase
{
    public BookingApiService(IHttpClientFactory f) : base(f) { }
    public Task<List<Booking>?> GetAllAsync() => _http.GetFromJsonAsync<List<Booking>>("api/bookings", _json);
    public Task<Booking?> GetByIdAsync(string id) => _http.GetFromJsonAsync<Booking>($"api/bookings/{id}", _json);
    public async Task<(bool success, string? error, Booking? booking)> CreateAsync(Booking booking)
    {
        var res = await _http.PostAsJsonAsync("api/bookings", booking, _json);
        if (res.IsSuccessStatusCode)
            return (true, null, await res.Content.ReadFromJsonAsync<Booking>(_json));
        var body = await res.Content.ReadAsStringAsync();
        return (false, body, null);
    }
    public Task UpdateAsync(string id, Booking booking) => _http.PutAsJsonAsync($"api/bookings/{id}", booking, _json);
    public Task CancelAsync(string id) => _http.PatchAsJsonAsync($"api/bookings/{id}/cancel", new { }, _json);
    public Task DeleteAsync(string id) => _http.DeleteAsync($"api/bookings/{id}");
}

// ─── Support Request API Service ─────────────────────────────────────────

public class SupportRequestApiService : ApiServiceBase
{
    public SupportRequestApiService(IHttpClientFactory f) : base(f) { }
    public Task<List<SupportRequest>?> GetAllAsync() => _http.GetFromJsonAsync<List<SupportRequest>>("api/supportrequests", _json);
    public Task<SupportRequest?> GetByIdAsync(string id) => _http.GetFromJsonAsync<SupportRequest>($"api/supportrequests/{id}", _json);
    public async Task<SupportRequest?> CreateAsync(SupportRequest req)
    {
        var res = await _http.PostAsJsonAsync("api/supportrequests", req, _json);
        return await res.Content.ReadFromJsonAsync<SupportRequest>(_json);
    }
    public Task UpdateAsync(string id, SupportRequest req) => _http.PutAsJsonAsync($"api/supportrequests/{id}", req, _json);
    public Task ResolveAsync(string id, string resolution) => _http.PatchAsJsonAsync($"api/supportrequests/{id}/resolve", new { Resolution = resolution }, _json);
    public Task DeleteAsync(string id) => _http.DeleteAsync($"api/supportrequests/{id}");
}
