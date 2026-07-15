using OrderManagementCoreAPI.Models;

namespace OrderManagementCoreAPI.Repositories
{
    public interface IOrderRepository
    {
        Task<List<OrderMaster>> GetAllAsync();
        Task<OrderMaster> GetByIdAsync(int id);

        Task<OrderMaster> AddAsync(OrderMaster item);
        Task UpdateAsync(OrderMaster item);
        Task Delete(int id);
    }
}
