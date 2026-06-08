using System.ComponentModel.DataAnnotations;

namespace Nexus_Communication_System.Models
{
    public class Admin
    {
        [Key]
        public int Admin_ID { get; set; }

        public string Admin_Name { get; set; }

        public string Username { get; set; }

        public string Password { get; set; }

        public string Role { get; set; }

        public DateTime Last_Login { get; set; }
    }
}