using IceCreamEShop.Core.DTOs.Order;
using IceCreamEShop.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IceCreamEShop.Core.Interfaces
{
    public interface IOrderItemRepository
    {
        Task<List<GetOrderItemDto>> GetItemsByOrderIdAsync(int orderId);
        void DeleteItems(IEnumerable<OrderItem> items);
    }
}
