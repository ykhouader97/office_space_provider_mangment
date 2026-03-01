using OfficeSpaceApp.API.Models;
using OfficeSpaceApp.API.Repositories;

namespace OfficeSpaceApp.API.Services;

public class InvoiceService
{
    private readonly InvoiceRepository _invoiceRepo;
    private readonly ContractRepository _contractRepo;

    public InvoiceService(InvoiceRepository invoiceRepo, ContractRepository contractRepo)
    {
        _invoiceRepo = invoiceRepo;
        _contractRepo = contractRepo;
    }

    public async Task<List<Invoice>> GenerateMonthlyInvoicesAsync(int month, int year)
    {
        var activeContracts = await _contractRepo.GetActiveAsync();
        var generated = new List<Invoice>();

        foreach (var contract in activeContracts)
        {
            // Skip if already generated
            if (await _invoiceRepo.ExistsForContractMonthAsync(contract.Id!, month, year))
                continue;

            var invoice = new Invoice
            {
                InvoiceNumber = $"INV-{year}{month:D2}-{DateTime.UtcNow.Ticks % 10000:D4}",
                ContractId = contract.Id!,
                CustomerId = contract.CustomerId,
                CustomerName = contract.CustomerName,
                SpaceName = contract.SpaceName,
                BillingMonth = month,
                BillingYear = year,
                Amount = contract.MonthlyRent,
                IssueDate = DateTime.UtcNow,
                DueDate = new DateTime(year, month, 1).AddMonths(1).AddDays(-1),
                Status = InvoiceStatus.Unpaid,
            };

            await _invoiceRepo.CreateAsync(invoice);
            generated.Add(invoice);
        }

        return generated;
    }

    public async Task UpdateOverdueInvoicesAsync()
    {
        var unpaid = await _invoiceRepo.GetByStatusAsync(InvoiceStatus.Unpaid);
        foreach (var invoice in unpaid.Where(i => i.DueDate < DateTime.UtcNow))
        {
            invoice.Status = InvoiceStatus.Overdue;
            await _invoiceRepo.UpdateAsync(invoice.Id!, invoice);
        }
    }
}
