using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Nexus_Communication_System.Models
{
    public class Service
    {
        [Key]
        public int Service_ID { get; set; }

        [ForeignKey("ServiceCategory")]
        public int Category_ID { get; set; }

        public string Service_Name { get; set; }

        public string Description { get; set; }

        public decimal Service_Charge { get; set; }

        public string Estimated_Time { get; set; }

        public string Warranty { get; set; }

        public string Service_Status { get; set; }

        public ServiceCategory? ServiceCategory { get; set; }

        public ICollection<Booking>? Bookings { get; set; }

        public ICollection<ServiceSchedule>? ServiceSchedules { get; set; }
    }
}