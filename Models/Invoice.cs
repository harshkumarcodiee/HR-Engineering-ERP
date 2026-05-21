namespace HREngineeringERP.Models
{
    public class Invoice
    {
        public int Id { get; set; }

        public int OrderId { get; set; }

        public string InvoiceNumber { get; set; }
            = string.Empty;

        public DateTime InvoiceDate { get; set; }

        public string BillTo { get; set; }
            = string.Empty;

        public string BillToGST { get; set; }
            = string.Empty;

        public string ShipTo { get; set; }
            = string.Empty;

        public string ShipToGST { get; set; }
            = string.Empty;

        public decimal SubTotal { get; set; }

        public decimal CGST { get; set; }

        public decimal SGST { get; set; }

        public decimal FinalTotal { get; set; }
    }
}