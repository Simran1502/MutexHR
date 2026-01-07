using System.ComponentModel.DataAnnotations;

namespace MutexHR.Models
{
    public class Employees
    {
        public int EmpId { get; set; }

        [Required]
        public string? EmpName { get; set; }

        [Required]
        public string? EmpDept { get; set; }

        [Required, EmailAddress]
        public string? EmpEmail { get; set; }

        public decimal Salary { get; set; }
    }
}
