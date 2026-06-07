using mock_test2.DTOs;
using mock_test2.Repository;

namespace mock_test2.Service
{
    public class OrderService : IOrderService
    {
        private readonly IOrderRepository _repository;

        public OrderService(IOrderRepository repository)
        {
            _repository = repository;
        }

        public async Task fulfillOrder(int id, PutStatusDTO request)
        {
            await _repository.fulfillOrder(id, request);
        }

        public async Task<GetOrderDTO> GetOrderById(int id)
        {
            return await _repository.GetOrderById(id);
        }
    }
}
