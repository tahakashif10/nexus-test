using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Nexus_Communication_System.Models
{
    public class Invoice
    {
        [Key]
        public int Invoice_ID { get; set; }

        [ForeignKey("Payment")]
        public int Payment_ID { get; set; }

        [ForeignKey("Booking")]
        public int Booking_ID { get; set; }

        public DateTime Invoice_Date { get; set; }

        public decimal Invoice_Amount { get; set; }

        public decimal Tax { get; set; }

        public decimal Net_Amount { get; set; }

        public Payment? Payment { get; set; }

        public Booking? Booking { get; set; }
    }
}