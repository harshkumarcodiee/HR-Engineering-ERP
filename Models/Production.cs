using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HREngineeringERP.Models
{
    public class Production
    {
        public int Id { get; set; }

        [Required]
        public int ProductId { get; set; }

        [ForeignKey("ProductId")]
        public Product? Product { get; set; }

        [Required]
        public int QuantityProduced { get; set; }

        [Required]
        public decimal ProductionCost { get; set; }

        public DateTime ProductionDate { get; set; }
            = DateTime.Now;
    }
}