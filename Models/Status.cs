using System.ComponentModel.DataAnnotations;

namespace mock_test2.Models
{
    public class Status
    {
        [Key]
        public int Id { get; set; }

        [MaxLength(50)]
        public string Name { get; set; } = string.Empty;

        public List<Order> Orders { get; set; } = new();
    }
}
