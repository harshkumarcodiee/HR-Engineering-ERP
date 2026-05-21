using System.ComponentModel.DataAnnotations;

namespace HREngineeringERP.Models
{
    public class Expense
    {
        public int Id { get; set; }

        [Required]
        public required string ExpenseType { get; set; }

        [Required]
        public decimal Amount { get; set; }

        public string? Notes { get; set; }

        public DateTime ExpenseDate { get; set; }
            = DateTime.Now;
    }
}