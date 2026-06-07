using mock_test2.DTOs;

namespace mock_test2.Service
{
    public interface IOrderService
    {
        Task<GetOrderDTO> GetOrderById(int id);

        Task fulfillOrder(int id, PutStatusDTO request);
    }
}
