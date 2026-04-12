using System.ComponentModel.DataAnnotations;
using System.Security.Cryptography;

namespace RUDRA.Models
{
    public class Money
    {
        [Key]
        public int mid { get; set; }
        public float money_gave { get; set; }
        public float money_recive { get; set; }
        public float money_pending { get; set; }
        public int aid { get; set; }
    }
}
