using IceCreamEShop.Core.DTOs.CartItem;
using IceCreamEShop.Core.Entities;
using IceCreamEShop.Core.Interfaces;
using IceCreamEShop.Repository.Data;
using Microsoft.EntityFrameworkCore;

namespace IceCreamEShop.Repository.Repositories
{
    public class CartItemRepository : ICartItemRepository
    {
        private readonly IceCreamEShopContext _context;
        public CartItemRepository(IceCreamEShopContext context)
        {
            _context = context;
        }
        public void Create(CartItem cartItem)
        {
            _context.CartItems.Add(cartItem);
        }

        public void Update(CartItem cartItem)
        {
            _context.CartItems.Update(cartItem);
        }

        public void Delete(CartItem cartItem)
        {
            _context.CartItems.Remove(cartItem);
        }

        public async Task<List<GetCartItemDto>> GetItemsAsync(int accountId)
        {
            return await _context.Database
                .SqlQuery<GetCartItemDto>($"EXEC usp_GetCartItems @AccountId = {accountId}")
                .ToListAsync();
        }

        public async Task<CartItem?> GetForUpdateAsync(int shoppingCartId, int productId)
        {
            return await _context.CartItems.SingleOrDefaultAsync(c => c.ShoppingCartId == shoppingCartId && c.ProductId == productId);
        }

        public void DeleteItems(IEnumerable<CartItem> items)
        {
            _context.CartItems.RemoveRange(items);
        }
    }
}
