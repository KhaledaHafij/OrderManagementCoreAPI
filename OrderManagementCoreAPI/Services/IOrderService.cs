using OrderManagementCoreAPI.Models;

namespace OrderManagementCoreAPI.Services
{
    public interface IOrderService
    {
        Task<List<OrderMaster>> GetAllAsync();
        Task<OrderMaster> GetByIdAsync(int id);

        Task<OrderMaster> CreateAsync(OrderMaster item);
        Task UpdateAsync(int id, OrderMaster item);
        Task DeleteAsync(int id);
    }
}
