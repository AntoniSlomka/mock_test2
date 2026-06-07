namespace mock_test2.DTOs
{
    public class GetOrderDTO
    {
        public int Id { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime? FulfilledAt { get; set; }

        public string Status { get; set; } = string.Empty;

        public GetClientDTO Client { get; set; }

        public List<GetProductDTO> Products { get; set; } = new();
    }
}
