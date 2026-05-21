using System.ComponentModel.DataAnnotations;

namespace HREngineeringERP.Models
{
    public class Order
    {
        public int Id { get; set; }

        [Required]
        public required string CustomerName { get; set; }

        [Required]
        public required string CustomerPhone { get; set; }

        public string InvoiceNumber { get; set; }
            = string.Empty;

        public decimal TotalAmount { get; set; }

        public decimal PaidAmount { get; set; }

        public decimal PendingAmount { get; set; }

        public string OrderStatus { get; set; }
            = "Pending";

        public string PaymentStatus { get; set; }
            = "Unpaid";

        public DateTime OrderDate { get; set; }
            = DateTime.Now;

        public ICollection<OrderItem>? OrderItems { get; set; }
    }
}