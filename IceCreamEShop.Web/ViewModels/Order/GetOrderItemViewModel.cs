using IceCreamEShop.Web.ViewModels.Product;

namespace IceCreamEShop.Web.ViewModels.Order
{
    public class GetOrderItemViewModel
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = null!;
        public int ProductPrice { get; set; }
        public string ProductPicUrl { get; set; } = null!;
        public int OrderInfoId { get; set; }
        public int PaymentAmount { get; set; }
        public int PaymentStatus { get; set; }
        public int Quantity { get; set; }
        //public int Quantity { get; set; }
        //public DisplayProductViewModel Product { get; set; } = null!;
    }
}
