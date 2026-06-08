using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Nexus_Communication_System.Models
{
    public class Payment
    {
        [Key]
        public int Payment_ID { get; set; }

        [ForeignKey("Booking")]
        public int Booking_ID { get; set; }

        [ForeignKey("Customer")]
        public int Customer_ID { get; set; }

        public DateTime Payment_Date { get; set; }

        public string Payment_Method { get; set; }

        public string Transaction_No { get; set; }

        public decimal Amount_Paid { get; set; }

        public decimal Tax_Amount { get; set; }

        public decimal Discount { get; set; }

        public decimal Final_Amount { get; set; }

        public string Payment_Status { get; set; }

        public Booking? Booking { get; set; }

        public Customer? Customer { get; set; }

        public Invoice? Invoice { get; set; }
    }
}