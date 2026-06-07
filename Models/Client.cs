using System.ComponentModel.DataAnnotations;

namespace mock_test2.Models
{
    public class Client
    {
        [Key]
        public int Id { get; set; }

        [MaxLength(50)]
        public string FirstName { get; set; } = string.Empty;

        [MaxLength(100)]
        public string LastName { get; set; } = string.Empty;

        public List<Order> Orders { get; set; } = new();
    }
}
