using System.ComponentModel.DataAnnotations;

namespace RUDRA.Models
{
    public class Area
    {
        [Key]
        public int area_id { get; set; }
        string AreaName { get; set; }
        string cityid { get; set; }
    }
}
