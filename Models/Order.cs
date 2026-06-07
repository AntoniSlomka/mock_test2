using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace mock_test2.Models
{
    public class Order
    {
        [Key]
        public int Id { get; set; }

        public DateTime CreatedAt { get; set; }
        
        public DateTime? FulfilledAt { get; set; }

        public int ClientId { get; set; }

        public Client Client { get; set; }

        public int StatusId { get; set; }

        public Status Status { get; set; }

        public List<ProductOrder> ProductOrders { get; set; } = new();

    }
}
