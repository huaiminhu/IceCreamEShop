namespace IceCreamEShop.Web.ViewModels.CartItem
{
    public class DisplayCartItemsViewModel
    {
        public List<GetCartItemViewModel> Items { get; set; } = null!;
        public int TotalPrice { get; set; }
    }
}
