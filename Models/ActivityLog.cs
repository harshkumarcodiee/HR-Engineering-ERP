using System.ComponentModel.DataAnnotations;

namespace HREngineeringERP.Models
{
    public class ActivityLog
    {
        public int Id { get; set; }

        [Required]
        public string Username { get; set; }
            = string.Empty;

        [Required]
        public string Action { get; set; }
            = string.Empty;

        public DateTime ActionTime { get; set; }
            = DateTime.Now;
    }
}