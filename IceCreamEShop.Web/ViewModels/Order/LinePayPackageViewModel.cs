using IceCreamEShop.Core.DTOs.Order;
using IceCreamEShop.Web.ViewModels.Product;
using System.ComponentModel.DataAnnotations;

namespace IceCreamEShop.Web.ViewModels.Order
{
    public class LinePayPackageViewModel
    {
        [Required]
        public string Id { get; set; } = null!;
        [Required]
        public List<LinePayPackageItemsViewModel> Products { get; set; } = null!;
    }
}
