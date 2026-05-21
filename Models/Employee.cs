using System.ComponentModel.DataAnnotations;

namespace HREngineeringERP.Models
{
    public class Employee
    {
        public int Id { get; set; }

        [Required]
        public required string EmployeeName { get; set; }

        [Required]
        public required string Designation { get; set; }

        [Required]
        public decimal Salary { get; set; }

        public string? PhoneNumber { get; set; }
    }
}