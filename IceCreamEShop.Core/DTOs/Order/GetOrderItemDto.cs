namespace IceCreamEShop.Core.DTOs.Order
{
    public class GetOrderItemDto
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
        //public ProductDto Product { get; set; } = null!;
    }
}
