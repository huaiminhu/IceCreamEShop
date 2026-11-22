namespace IceCreamEShop.Web.ViewModels.CartItem
{
    public class GetCartItemViewModel
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = null!;
        public string ProductPicUrl { get; set; } = null!;
        public int ProductPrice { get; set; }
        public int Quantity { get; set; }
    }
}
