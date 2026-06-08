using System.ComponentModel.DataAnnotations;

namespace Nexus_Communication_System.Models
{
    public class Customer
    {
        [Key]
        public int Customer_ID { get; set; }

        [Required]
        public string First_Name { get; set; }

        [Required]
        public string Last_Name { get; set; }

        public string Gender { get; set; }

        public DateTime Date_Of_Birth { get; set; }

        public string Address { get; set; }

        public string City { get; set; }

        public string State { get; set; }

        public string Postal_Code { get; set; }

        public string Phone_Number { get; set; }

        public string Email { get; set; }

        public DateTime Registration_Date { get; set; }

        public string Username { get; set; }

        public string Password { get; set; }

        public string Status { get; set; }

        public ICollection<Booking>? Bookings { get; set; }

        public ICollection<Feedback>? Feedbacks { get; set; }
    }
}