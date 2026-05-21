using System.ComponentModel.DataAnnotations;

namespace HREngineeringERP.Models
{
    public class Product
    {
        public int Id { get; set; }

        [Required]
        public required string ProductName { get; set; }

        [Required]
        public required string ProductType { get; set; }

        public decimal CostPrice { get; set; }

        public decimal SellingPrice { get; set; }

        public int StockQuantity { get; set; }

        public int MinimumStock { get; set; }
    }
}