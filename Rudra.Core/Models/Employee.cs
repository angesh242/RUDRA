using System.ComponentModel.DataAnnotations;

namespace Rudra.Core.Models
{
    public class Employee
    {
        [Key]
        public int EmpId { get; set; }
        public string? Name { get; set; }
        public int Age { get; set; }
        public int? Mobile { get; set; }
        public string? Address { get; set; }
        public int? AdharCard { get; set; }
        public string? UserId { get; set; }
        public string? Pswd { get; set; }
        public int RId { get; set; }
        public int area_Id { get; set; }
    }
}

//Need to Add more table Garahak (who take money and return money)