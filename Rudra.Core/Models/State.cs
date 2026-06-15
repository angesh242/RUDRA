using System.ComponentModel.DataAnnotations;
using System.Security.Cryptography;

namespace RUDRA.Core.Models
{
    public class State
    {
        [Key]
        public int sid { get; set; }
        public string sname { get; set; }
        public int cid { get; set; }
    }
}
