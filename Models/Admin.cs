using System.ComponentModel.DataAnnotations;

namespace HREngineeringERP.Models
{
    public class Admin
    {
        public int Id { get; set; }

        [Required]
        public required string Email { get; set; }

        [Required]
        public required string Password { get; set; }
    }
}