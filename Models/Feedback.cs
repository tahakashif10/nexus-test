using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Nexus_Communication_System.Models
{
    public class Feedback
    {
        [Key]
        public int Feedback_ID { get; set; }

        [ForeignKey("Customer")]
        public int Customer_ID { get; set; }

        [ForeignKey("Booking")]
        public int Booking_ID { get; set; }

        public int Rating { get; set; }

        public string? Comments { get; set; }

        public DateTime Feedback_Date { get; set; }

        public string Response_Status { get; set; }

        public Customer? Customer { get; set; }

        public Booking? Booking { get; set; }
    }
}