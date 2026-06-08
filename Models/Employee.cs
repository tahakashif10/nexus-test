using System.ComponentModel.DataAnnotations;

namespace Nexus_Communication_System.Models
{
    public class Employee
    {
        [Key]
        public int Employee_ID { get; set; }

        public string Employee_Name { get; set; }

        public string Gender { get; set; }

        public string Address { get; set; }

        public string Phone_Number { get; set; }

        public string Email { get; set; }

        public string Designation { get; set; }

        public DateTime Joining_Date { get; set; }

        public decimal Salary { get; set; }

        public string Experience { get; set; }

        public string Username { get; set; }

        public string Password { get; set; }

        public string Employee_Status { get; set; }

        public ICollection<Booking>? Bookings { get; set; }

        public ICollection<ServiceSchedule>? ServiceSchedules { get; set; }
    }
}