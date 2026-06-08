using System.ComponentModel.DataAnnotations;

namespace Nexus_Communication_System.Models
{
    public class ServiceCategory
    {
        [Key]
        public int Category_ID { get; set; }

        public string Category_Name { get; set; }

        public string Description { get; set; }

        public ICollection<Service>? Services { get; set; }
    }
}