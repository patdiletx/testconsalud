namespace InvoicesAPI.Models
{
    public class BuyerPurchasesSummary
    {
        public string BuyerRut { get; set; }
        public double TotalAmount { get; set; }
        public int InvoiceCount { get; set; }
    }

    public class InvoicesByComuna
    {
        public double Comuna { get; set; }
        public List<Invoice> Invoices { get; set; } = new List<Invoice>();
        public double TotalAmount { get; set; }
        public int InvoiceCount { get; set; }
    }

    public class TopBuyer
    {
        public string BuyerRut { get; set; }
        public int PurchaseCount { get; set; }
        public double TotalAmount { get; set; }
    }
}