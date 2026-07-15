using Microsoft.EntityFrameworkCore;
using OrderManagementCoreAPI.Data;
using OrderManagementCoreAPI.Models;

namespace OrderManagementCoreAPI.Repositories
{
    public class OrderRepository : IOrderRepository
    {
        private readonly AppDbContext _context;

        public OrderRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<OrderMaster>> GetAllAsync()
        {
            return await _context.OrderMasters.Include(x => x.OrderDetails).ToListAsync();
        }

        public async Task<OrderMaster?> GetByIdAsync(int id)
        {
            return await _context.OrderMasters.Include(x => x.OrderDetails).FirstOrDefaultAsync(x => x.OrderId == id);
        }

        public async Task<OrderMaster> AddAsync(OrderMaster item)
        {
            _context.OrderMasters.Add(item);
            await _context.SaveChangesAsync();
            return item;
        }

        public async Task UpdateAsync(OrderMaster item)
        {
            _context.OrderMasters.Update(item);
            await _context.SaveChangesAsync();
        }

        public async Task Delete(int id)
        {
            var data = await _context.OrderMasters.Include(x => x.OrderDetails).FirstOrDefaultAsync(x => x.OrderId == id);
            if (data != null)
            {
                _context.OrderMasters.Remove(data);
                await _context.SaveChangesAsync();
            }
        }
    }
}