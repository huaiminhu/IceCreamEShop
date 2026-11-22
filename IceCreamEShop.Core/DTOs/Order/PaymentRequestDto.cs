
using System.Text.Json.Serialization;

namespace IceCreamEShop.Core.DTOs.Order
{
    public class PaymentRequestDto
    {
        [JsonPropertyName("amount")]
        public int Amount { get; set; }
        [JsonPropertyName("currency")]
        public string Currency { get; set; } = "TWD";
        [JsonPropertyName("orderId")]
        public string OrderId { get; set; } = null!;
        [JsonPropertyName("packages")]
        public List<LinePayPackageDto>? Packages { get; set; }
        [JsonPropertyName("redirectUrls")]
        public LinePayRedirectUrlsDto RedirectUrls { get; set; } = new LinePayRedirectUrlsDto();
    }
}
