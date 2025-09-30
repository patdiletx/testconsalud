using InvoicesAPI.Models;
using System.Text.Json;

namespace InvoicesAPI.Data
{
    public class InvoiceRepository : IInvoiceRepository
    {
        private readonly List<Invoice> _invoices;

        public InvoiceRepository()
        {
            var jsonPath = Path.Combine(AppContext.BaseDirectory, "Data", "JsonEjemplo.json");
            var jsonString = File.ReadAllText(jsonPath);
            _invoices = JsonSerializer.Deserialize<List<Invoice>>(jsonString) ?? new List<Invoice>();
        }

        public Task<IEnumerable<Invoice>> GetAllInvoicesAsync()
        {
            var invoicesWithCalculatedTotals = _invoices.Select(invoice =>
            {
                invoice.TotalFactura = invoice.CalculatedTotal;
                return invoice;
            });
            return Task.FromResult<IEnumerable<Invoice>>(invoicesWithCalculatedTotals);
        }

        public Task<IEnumerable<Invoice>> GetInvoicesByBuyerRutAsync(string buyerRut)
        {
            var invoices = _invoices.Where(i => i.GetBuyerRutWithDv().Equals(buyerRut, StringComparison.OrdinalIgnoreCase))
                                   .Select(invoice =>
                                   {
                                       invoice.TotalFactura = invoice.CalculatedTotal;
                                       return invoice;
                                   });
            return Task.FromResult<IEnumerable<Invoice>>(invoices);
        }

        public Task<TopBuyer> GetTopBuyerAsync()
        {
            var topBuyer = _invoices
                .GroupBy(i => i.GetBuyerRutWithDv())
                .Select(g => new TopBuyer
                {
                    BuyerRut = g.Key,
                    PurchaseCount = g.Count(),
                    TotalAmount = g.Sum(i => i.CalculatedTotal)
                })
                .OrderByDescending(b => b.PurchaseCount)
                .ThenByDescending(b => b.TotalAmount)
                .FirstOrDefault();

            return Task.FromResult(topBuyer);
        }

        public Task<IEnumerable<BuyerPurchasesSummary>> GetBuyersPurchasesSummaryAsync()
        {
            var summary = _invoices
                .GroupBy(i => i.GetBuyerRutWithDv())
                .Select(g => new BuyerPurchasesSummary
                {
                    BuyerRut = g.Key,
                    TotalAmount = g.Sum(i => i.CalculatedTotal),
                    InvoiceCount = g.Count()
                })
                .OrderByDescending(s => s.TotalAmount);

            return Task.FromResult<IEnumerable<BuyerPurchasesSummary>>(summary);
        }

        public Task<IEnumerable<InvoicesByComuna>> GetInvoicesGroupedByComunaAsync()
        {
            var grouped = _invoices
                .GroupBy(i => i.ComunaComprador)
                .Select(g => new InvoicesByComuna
                {
                    Comuna = g.Key,
                    Invoices = g.Select(invoice =>
                    {
                        invoice.TotalFactura = invoice.CalculatedTotal;
                        return invoice;
                    }).ToList(),
                    TotalAmount = g.Sum(i => i.CalculatedTotal),
                    InvoiceCount = g.Count()
                })
                .OrderBy(c => c.Comuna);

            return Task.FromResult<IEnumerable<InvoicesByComuna>>(grouped);
        }

        public Task<IEnumerable<Invoice>> GetInvoicesByComunaAsync(double comuna)
        {
            var invoices = _invoices.Where(i => i.ComunaComprador == comuna)
                                   .Select(invoice =>
                                   {
                                       invoice.TotalFactura = invoice.CalculatedTotal;
                                       return invoice;
                                   });
            return Task.FromResult<IEnumerable<Invoice>>(invoices);
        }
    }
} 