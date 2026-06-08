using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Nexus_Communication_System.Models
{
    public class Booking
    {
        [Key]
        public int Booking_ID { get; set; }

        [ForeignKey("Customer")]
        public int Customer_ID { get; set; }

        [ForeignKey("Service")]
        public int Service_ID { get; set; }

        [ForeignKey("Employee")]
        public int Employee_ID { get; set; }

        [ForeignKey("ServiceSchedule")]
        public int Schedule_ID { get; set; }

        public DateTime Booking_Date { get; set; }

        public DateTime Service_Date { get; set; }

        public TimeSpan Booking_Time { get; set; }

        public int Quantity { get; set; }

        public decimal Total_Amount { get; set; }

        public decimal Advance_Payment { get; set; }

        public string Booking_Status { get; set; }

        public string? Remarks { get; set; }

        public Customer? Customer { get; set; }

        public Service? Service { get; set; }

        public Employee? Employee { get; set; }

        public ServiceSchedule? ServiceSchedule { get; set; }

        public ICollection<Payment>? Payments { get; set; }

        public ICollection<Feedback>? Feedbacks { get; set; }
    }
}