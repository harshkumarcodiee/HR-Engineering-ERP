using HREngineeringERP.Models;

namespace HREngineeringERP.ViewModels
{
    public class InvoiceViewModel
    {
        public Order? Order { get; set; }

        // BILL TO

        public string BillTo { get; set; }
            = string.Empty;

        public string BillToGST { get; set; }
            = string.Empty;

        // SHIP TO

        public string ShipTo { get; set; }
            = string.Empty;

        public string ShipToGST { get; set; }
            = string.Empty;

        // INVOICE

        public string InvoiceNumber { get; set; }
            = string.Empty;

        public DateTime InvoiceDate { get; set; }
            = DateTime.Now;
    }
}