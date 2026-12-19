using IceCreamEShop.Core.Common;
using IceCreamEShop.Core.DTOs.Product;

namespace IceCreamEShop.Service.Services.IServices
{
    public interface IProductService
    {
        Task<ProductDto?> GetProductAsync(int id);
        Task<(List<ProductDto> dtos, int totalCount)> GetPageProductsAsync(int? category, int pageNumber, int pageSize);
        Task<(List<ProductDto> dtos, int totalCount)> ProductByCategoryAsync(int category, int pageNumber, int pageSize);
        Task<int> CreateProductAsync(ProductDto dto);
        Task<int> UpdateProductAsync(UpdateProductDto dto);
        Task<int> DeleteProductAsync(int productId);
    }
}
