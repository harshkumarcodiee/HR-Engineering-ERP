using System.ComponentModel.DataAnnotations;

namespace HREngineeringERP.ViewModels
{
    public class LoginViewModel
    {
        [Required]
        public required string Email { get; set; }

        [Required]
        public required string Password { get; set; }
    }
}