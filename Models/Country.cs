using System.ComponentModel.DataAnnotations;
using System.Security.Cryptography;

namespace RUDRA.Models
{
    public class Country
    {
        [Key]
        public int cid { get; set; }
        [Display(Name="Country")]
        public string cname { get; set; }
    }
}
