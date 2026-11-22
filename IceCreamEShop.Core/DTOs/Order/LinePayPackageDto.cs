using IceCreamEShop.Core.DTOs.Product;
using System.Text.Json.Serialization;

namespace IceCreamEShop.Core.DTOs.Order
{
    public class LinePayPackageDto
    {
        [JsonPropertyName("id")]
        public string Id { get; set; } = null!;

        [JsonPropertyName("amount")]
        public int Amount { get; set; }

        [JsonPropertyName("products")]
        public List<LinePayPackageItemsDto> Products { get; set; } = null!;
    }
}
