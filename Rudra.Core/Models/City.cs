using System.ComponentModel.DataAnnotations;

namespace RUDRA.Core.Models
{
    public class City
    {
        [Key]
        public int cityid { get; set; }
        public string cityname { get; set; }
        public int sid { get; set; }
    }
}
