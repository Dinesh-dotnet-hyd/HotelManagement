using System.ComponentModel.DataAnnotations;

namespace CustomerSide_API.Models
{
    public class Customer
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
    }
}
