using System.ComponentModel.DataAnnotations;

namespace IceCreamEShop.Web.ViewModels.Order
{
    public class CreateOrderViewModel
    {
        [Required]
        public List<CreateItemViewModel> OrderItems { get; set; } = null!;
    }
}
