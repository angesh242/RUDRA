using System.ComponentModel.DataAnnotations;

namespace RUDRA.Core.Models
{
    public class Country
    {
        [Key]
        public int cid { get; set; }
        [Display(Name="Country")]
        public string cname { get; set; }
    }
}
