using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Nexus_Communication_System.Models
{
    public class ServiceSchedule
    {
        [Key]
        public int Schedule_ID { get; set; }

        [ForeignKey("Employee")]
        public int Employee_ID { get; set; }

        [ForeignKey("Service")]
        public int Service_ID { get; set; }

        public DateTime Available_Date { get; set; }

        public TimeSpan Start_Time { get; set; }

        public TimeSpan End_Time { get; set; }

        public string Availability_Status { get; set; }

        public Employee? Employee { get; set; }

        public Service? Service { get; set; }

        public ICollection<Booking>? Bookings { get; set; }
    }
}