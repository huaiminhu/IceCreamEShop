
using IceCreamEShop.Core.Entities;

namespace IceCreamEShop.Core.Interfaces
{
    public interface IShoppingCartRepository
    {
        void Create(ShoppingCart cart);
        Task<ShoppingCart?> GetByAccountIdAsync(int userAccountId);
        Task<ShoppingCart?> GetForUpdateAsync(int userAccountId);
        void Delete(ShoppingCart cart);
        Task<int> ClearCartAsync(int userAccountId);
    }
}
