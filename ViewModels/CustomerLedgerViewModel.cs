using HREngineeringERP.Models;

namespace HREngineeringERP.ViewModels
{
    public class CustomerLedgerViewModel
    {
        public string CustomerName { get; set; } = "";

        public decimal TotalInvoices { get; set; }

        public decimal PendingAmount { get; set; }

        public List<Invoice> Invoices { get; set; }
            = new();
    }
}