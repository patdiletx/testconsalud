using InvoicesAPI.Models;

namespace InvoicesAPI.Data
{
    public interface IInvoiceRepository
    {
        Task<IEnumerable<Invoice>> GetAllInvoicesAsync();
        Task<IEnumerable<Invoice>> GetInvoicesByBuyerRutAsync(string buyerRut);
        Task<TopBuyer> GetTopBuyerAsync();
        Task<IEnumerable<BuyerPurchasesSummary>> GetBuyersPurchasesSummaryAsync();
        Task<IEnumerable<InvoicesByComuna>> GetInvoicesGroupedByComunaAsync();
        Task<IEnumerable<Invoice>> GetInvoicesByComunaAsync(double comuna);
    }
}