using IceCreamEShop.Core.Entities;
using IceCreamEShop.Core.Common;

namespace IceCreamEShop.Core.Interfaces
{
    public interface IProductRepository
    {
        Task<Product?> GetByIdAsync(int id);
        Task<Product?> GetForUpdateAsync(int id);
        Task<(List<Product> Products, int totalCount)> GetProductsAsync(int? category, int pageNumber, int pageSize);
        Task<(List<Product> Products, int totalCount)> GetProductsByCategoryAsync(int category, int pageNumber, int pageSize);
        Task<PageObject<Product>?> GetPageProductsAsync(int pageNumber, int pageSize);
        void Create(Product product);
        void Update(Product product);
        void Delete(Product product);
    }
}
