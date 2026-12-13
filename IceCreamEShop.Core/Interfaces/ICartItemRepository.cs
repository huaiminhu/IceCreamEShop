using IceCreamEShop.Core.DTOs.CartItem;
using IceCreamEShop.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IceCreamEShop.Core.Interfaces
{
    public interface ICartItemRepository
    {
        Task<List<GetCartItemDto>> GetItemsAsync(int accountId);
        void Create(CartItem cartItem);
        void Update(CartItem cartItem);
        void Delete(CartItem cartItem);
        Task<CartItem?> GetForUpdateAsync(int shoppingCartId, int productId);
        void DeleteItems(IEnumerable<CartItem> items);
    }
}
