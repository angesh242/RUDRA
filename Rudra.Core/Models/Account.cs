using Microsoft.Identity.Client;
using System.ComponentModel.DataAnnotations;
using System.Net;
using System.Security.Cryptography;

namespace RUDRA.Core.Models
{
    public class Account
    {
        [Key]
        public int aid { get; set; }
        public string account_holder_name { get; set; }
        public int account_holder_age { get; set; }
        public int mobile { get; set; }
        public string address { get; set; }
        public int account_holder_adharcard { get; set; }
        public int pin_code { get; set; }
        public string active_status { get; set; }
    }
}
