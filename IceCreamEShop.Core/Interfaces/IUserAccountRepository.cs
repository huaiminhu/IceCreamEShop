using IceCreamEShop.Core.Entities;

namespace IceCreamEShop.Core.Interfaces
{
    public interface IUserAccountRepository
    {
        Task<UserAccount?> GetByIdAsync(int id);
        Task<UserAccount?> GetByEmailAsync(string email);
        Task<bool> IsEmailUniqueAsync(string email);
        Task<UserAccount?> GetForUpdateAsync(int id);
        void Create(UserAccount user);
        void Update(UserAccount user);
        void Delete(UserAccount user);
    }
}
