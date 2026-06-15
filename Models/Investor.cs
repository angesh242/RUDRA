using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;

namespace RUDRA.Models
{
    public class Investor
    {
        [Key]
        public int investorId { get; set; }
        public string Investor_Name { get; set; }
        public int age { get; set; }
        public int adharcard { get; set; }
        public string active_status { get; set; }
        public decimal invest_money { get; set; }
        public decimal return_money { get; set; }
        public decimal pendingmoney { get; set; }
        public int mobileno { get; set; }
    }
}
