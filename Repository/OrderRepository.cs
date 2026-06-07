using Microsoft.EntityFrameworkCore;
using mock_test2.DTOs;
using mock_test2.Infrastructure;

namespace mock_test2.Repository
{
    public class OrderRepository : IOrderRepository
    {
        private readonly DatabaseContext _context;

        public OrderRepository(DatabaseContext context)
        {
            _context = context;
        }

        public async Task<GetOrderDTO> GetOrderById(int id)
        {
            var order = await _context.Orders
                .Include(o => o.Status)
                .Include(o => o.Client)
                .Include(o => o.ProductOrders)
                    .ThenInclude(po => po.Product)
                .FirstOrDefaultAsync(o => o.Id == id);

            if (order is null) throw new KeyNotFoundException($"Order with id: {id} not found");

            var result = new GetOrderDTO
            {
                Id = order.Id,
                CreatedAt = order.CreatedAt,
                FulfilledAt = order.FulfilledAt,
                Status = order.Status.Name,
                Client = new GetClientDTO
                {
                    FirstName = order.Client.FirstName,
                    LastName = order.Client.LastName
                },
                Products = order.ProductOrders
                .Where(p => p.OrderId == id)
                .Select(p => new GetProductDTO
                {
                    Name = p.Product.Name,
                    Price = p.Product.Price,
                    Amount = p.Amount
                }).ToList()
            };

            return result;
        }

        public async Task fulfillOrder(int id, PutStatusDTO request)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var order = await _context.Orders
                .Include(o => o.Status)
                .Include(o => o.ProductOrders)
                .FirstOrDefaultAsync(o => o.Id == id);

                if (order is null) throw new KeyNotFoundException($"Order with id: {id} not found");

                if (order.Status.Name == "Completed") throw new InvalidOperationException($"Order already has status 'Completed'");

                var status = await _context.Statuses.FirstOrDefaultAsync(s => s.Name == request.StatusName);

                if (status is null) throw new KeyNotFoundException($"Status: '${request.StatusName}' not found");

                order.Status = status;
                order.FulfilledAt = DateTime.UtcNow;
                foreach (var op in order.ProductOrders)
                {
                    _context.ProductOrders.Remove(op);
                }

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
            
        }
    }
}
