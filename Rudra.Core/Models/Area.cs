using System.ComponentModel.DataAnnotations;

namespace RUDRA.Core.Models
{
    public class Area
    {
        [Key]
        public int area_id { get; set; }
        public string? AreaName { get; set; }
        public int cityid { get; set; }
    }
}
