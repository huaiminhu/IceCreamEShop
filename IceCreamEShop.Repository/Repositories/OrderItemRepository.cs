using IceCreamEShop.Core.DTOs.Order;
using IceCreamEShop.Core.Entities;
using IceCreamEShop.Core.Interfaces;
using IceCreamEShop.Repository.Data;
using Microsoft.EntityFrameworkCore;

namespace IceCreamEShop.Repository.Repositories
{
    public class OrderItemRepository : IOrderItemRepository
    {
        private readonly IceCreamEShopContext _context;
        public OrderItemRepository(IceCreamEShopContext context)
        {
            _context = context;
        }

        public async Task<List<GetOrderItemDto>> GetItemsByOrderIdAsync(int orderId)
        {
            return await _context.Database
                .SqlQuery<GetOrderItemDto>($"EXEC usp_GetOrderItems @OrderId = {orderId}")
                .ToListAsync();
        }

        public void DeleteItems(IEnumerable<OrderItem> items)
        {
            _context.OrderItems.RemoveRange(items);
        }
    }
}
