using System.ComponentModel.DataAnnotations;

namespace Rudra.Core.Models
{
    public class Employee
    {
        [Key]
        public int EmpId { get; set; }
        public string? Name { get; set; }
        public int Age { get; set; }
        public string? Mobile { get; set; }
        public string? Address { get; set; }
        public string? AdharCard { get; set; }
    }
}
