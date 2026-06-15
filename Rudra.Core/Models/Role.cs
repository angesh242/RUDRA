using System.ComponentModel.DataAnnotations;
using System.Security.Cryptography;

namespace RUDRA.Core.Models
{
    public class Role
    {
        [Key]
        public int rid { get; set; }
        public string role_name { get; set; }
    }
}
