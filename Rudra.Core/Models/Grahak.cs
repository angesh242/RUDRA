using System.ComponentModel.DataAnnotations;

namespace RUDRA.Core.Models
{
    public class Grahak
    {
        [Key]
        public int Gid { get; set; }
        public string Name { get; set; }
        public int Age { get; set; }
        public int Mobile { get; set; }
        public string Address { get; set; }
        public int AdharCard { get; set; }
        public int cityid { get; set; }
        public int area_Id { get; set; }
    }
}
