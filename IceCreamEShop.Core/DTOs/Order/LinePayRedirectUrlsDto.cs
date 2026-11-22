
using System.Text.Json.Serialization;

namespace IceCreamEShop.Core.DTOs.Order
{
    public class LinePayRedirectUrlsDto
    {
        [JsonPropertyName("confirmUrl")]
        public string ConfirmUrl { get; set; } = string.Empty;

        [JsonPropertyName("cancelUrl")]
        public string CancelUrl { get; set; } = string.Empty;
    }
}
