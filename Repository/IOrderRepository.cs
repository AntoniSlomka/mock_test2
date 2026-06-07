using mock_test2.DTOs;

namespace mock_test2.Repository
{
    public interface IOrderRepository
    {
        Task<GetOrderDTO> GetOrderById(int id);

        Task fulfillOrder(int id, PutStatusDTO request);
    }
}
