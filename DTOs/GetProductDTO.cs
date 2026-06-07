using Microsoft.EntityFrameworkCore;

namespace mock_test2.DTOs
{
    public class GetProductDTO
    {
        public string Name { get; set; } = string.Empty;

        public decimal Price { get; set; }

        public int Amount { get; set; }

    }
}
