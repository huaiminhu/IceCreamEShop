
using IceCreamEShop.Core.Entities;
using IceCreamEShop.Core.Interfaces;
using IceCreamEShop.Repository.Data;
using Microsoft.EntityFrameworkCore;

namespace IceCreamEShop.Repository.Repositories
{
    public class ShoppingCartRepository : IShoppingCartRepository
    {
        private readonly IceCreamEShopContext _context;
        public ShoppingCartRepository(IceCreamEShopContext context)
        {
            _context = context;
        }

        public void Create(ShoppingCart cart)
        {
            _context.ShoppingCarts.Add(cart);
        }

        public async Task<ShoppingCart?> GetByAccountIdAsync(int userAccountId)
        {
            return await _context.ShoppingCarts.AsNoTracking()
                .Include(c => c.CartItems)
                .FirstOrDefaultAsync(c => c.UserAccountId == userAccountId);
        }

        public async Task<ShoppingCart?> GetForUpdateAsync(int userAccountId)
        {
            return await _context.ShoppingCarts
                .Include(c => c.CartItems)
                .FirstOrDefaultAsync(c => c.UserAccountId == userAccountId);
        }

        public void Delete(ShoppingCart cart)
        {
            _context.ShoppingCarts.Remove(cart);
        }

        public async Task<int> ClearCartAsync(int userAccountId)
        {
            return await _context.Database
                .ExecuteSqlAsync($"EXEC usp_ClearCart @AccountId = {userAccountId}");
        }
    }
}
