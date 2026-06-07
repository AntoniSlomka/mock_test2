using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace mock_test2.Models
{
    public class Product
    {
        [Key]
        public int Id { get; set; }

        [MaxLength(50)]
        public string Name { get; set; } = string.Empty;

        [Precision(10, 2)]
        public decimal Price { get; set; }

        public List<ProductOrder> ProductOrders { get; set; } = new();

    }
}
