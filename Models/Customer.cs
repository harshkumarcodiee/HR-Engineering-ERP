using System.ComponentModel.DataAnnotations;

namespace HREngineeringERP.Models
{
    public class Customer
    {
        public int Id { get; set; }

        [Required]
        public required string CustomerName { get; set; }

        [Required]
        public required string PhoneNumber { get; set; }

        public string? Address { get; set; }

        public decimal PendingAmount { get; set; }
    }
}