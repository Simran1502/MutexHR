using System.ComponentModel.DataAnnotations;

namespace MutexHR.Models
{
    public class Admins
    {
        [Required]
        public string? UserName { get; set; }

        [Required]
        public string? Password { get; set; }
    }
}
