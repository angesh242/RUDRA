using System.ComponentModel.DataAnnotations;

namespace Rudra.Core.Models
{
    public class Investors
    {
        [Key]
        public int Id { get; set; }
        public string? Name { get; set; }
        public int Age { get; set; }
        public int AdharCard { get; set; }
        public string? ActiveStatus { get; set; }
        public decimal InvestMoney { get; set; }
        public decimal ReturnMoney { get; set; }
        public decimal PendingMoney { get; set; }
        public int MobileNo { get; set; }
    }
}
