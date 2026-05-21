// Models/Payment.cs

using System.ComponentModel.DataAnnotations;

namespace HREngineeringERP.Models
{
    public class Payment
    {
        public int Id { get; set; }

        public int CustomerId { get; set; }

        public Customer? Customer { get; set; }

        [Required]
        public decimal Amount { get; set; }

        public DateTime PaymentDate { get; set; }
            = DateTime.Now;

        public string? Remarks { get; set; }
    }
}