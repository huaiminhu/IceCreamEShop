using IceCreamEShop.Core.DTOs.Order;
using System.ComponentModel.DataAnnotations;

namespace IceCreamEShop.Web.ViewModels.Order
{
    public class PaymentRequestViewModel
    {
        [Required]
        public string OrderId { get; set; } = null!;
        public List<LinePayPackageViewModel>? Packages { get; set; }
        [Required]
        public string Provider { get; set; } = null!;
    }
}
