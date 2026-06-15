using System.ComponentModel.DataAnnotations;

namespace RUDRA.Core.Models
{
    public class Money_History
    {
        [Key]
        public int mhid { get; set; }
        public float money_gave { get; set; }
        public float money_recive { get; set; }
        public float money_pending { get; set; }
        public int aid { get; set; }

    }
}
