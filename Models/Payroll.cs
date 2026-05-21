using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HREngineeringERP.Models
{
    public class Payroll
    {
        public int Id { get; set; }

        [Required]
        public int EmployeeId { get; set; }

        [ForeignKey("EmployeeId")]
        public Employee? Employee { get; set; }

        public int Month { get; set; }

        public int Year { get; set; }

        public decimal BasicSalary { get; set; }

        public int TotalWorkingDays { get; set; }

        public double TotalWorkingHours { get; set; }

        public decimal FinalSalary { get; set; }

        public string PaymentStatus { get; set; }
            = "Pending";
    }
}