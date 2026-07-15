using Microsoft.AspNetCore.Http.HttpResults;
using OrderManagementCoreAPI.Models;
using OrderManagementCoreAPI.Repositories;

namespace OrderManagementCoreAPI.Services
{
    public class OrderService : IOrderService
    {
        private readonly IOrderRepository _repo;
        public OrderService(IOrderRepository repo)
        {
            _repo = repo;
        }
        public async Task<List<OrderMaster>> GetAllAsync()
        {
            return await _repo.GetAllAsync();
        }
        public async Task<OrderMaster> GetByIdAsync(int id)
        {
            return await _repo.GetByIdAsync(id);
        }

        public async Task<OrderMaster> CreateAsync(OrderMaster item)
        {
            return await _repo.AddAsync(item);

        }
        public async Task UpdateAsync(int id, OrderMaster item)
        {
            var existing = await _repo.GetByIdAsync(id);
            if (existing == null)
                throw new Exception("Data Not Found");

            existing.CustomerName = item.CustomerName;
            existing.OrderDate = item.OrderDate;
            existing.OrderDetails = item.OrderDetails;
            await _repo.UpdateAsync(existing);
        }
        public async Task DeleteAsync(int id)
        {
            await _repo.Delete(id);
        }
    }
}
