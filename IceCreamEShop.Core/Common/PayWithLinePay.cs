using IceCreamEShop.Core.DTOs.Order;
using IceCreamEShop.Core.Entities;
using System.Net.Http;
using System.Runtime;
using System.Text;
using System.Text.Json;

namespace IceCreamEShop.Core.Common
{
    public class PayWithLinePay
    {
        public async static Task<string?> PayAsync(HttpClient httpClient, LinePaySettings settings, PaymentRequestDto dto)
        {
            var paymentEndPoint = "/v4/payments/request";
            var nonce = Guid.NewGuid().ToString();
            var jsonBody = JsonSerializer.Serialize(dto);
            var signature = LinePaySignUtility.CreateSignature(settings.ChannelSecret, paymentEndPoint, jsonBody, nonce);
            var request = new HttpRequestMessage(HttpMethod.Post, settings.SandboxUrl + paymentEndPoint);
            request.Headers.Add("X-LINE-ChannelId", settings.ChannelId);
            request.Headers.Add("X-LINE-Authorization-Nonce", nonce);
            request.Headers.Add("X-LINE-Authorization", signature);
            request.Content = new StringContent(jsonBody, Encoding.UTF8, "application/json");
            var response = await httpClient.SendAsync(request);
            var result = await response.Content.ReadAsStringAsync();
            using var doc = JsonDocument.Parse(result);
            var returnCode = doc.RootElement.GetProperty("returnCode").GetString();
            return returnCode == "0000" ? doc.RootElement.GetProperty("info").GetProperty("paymentUrl").GetProperty("web").GetString() : null;
        }

        public async static Task<string?> ComfirmAsync(HttpClient httpClient, LinePaySettings settings, OrderInfo order, LinePayConfirmDto dto)
        {
            var confirmEndPoint = $"/v4/payments/{dto.TransactionId}/confirm";
            var nonce = Guid.NewGuid().ToString();
            var confirmBody = new { amount = order.PaymentAmount, currency = "TWD" };
            var jsonBody = JsonSerializer.Serialize(confirmBody);
            var signature = LinePaySignUtility.CreateSignature(settings.ChannelSecret, confirmEndPoint, jsonBody, nonce);
            var request = new HttpRequestMessage(HttpMethod.Post, settings.SandboxUrl + confirmEndPoint);
            request.Headers.Add("X-LINE-ChannelId", settings.ChannelId);
            request.Headers.Add("X-LINE-Authorization-Nonce", nonce);
            request.Headers.Add("X-LINE-Authorization", signature);
            request.Content = new StringContent(jsonBody, Encoding.UTF8, "application/json");

            var response = await httpClient.SendAsync(request);
            if (!response.IsSuccessStatusCode)
            {
                return "";
            }
            var result = await response.Content.ReadAsStringAsync();
            using var doc = JsonDocument.Parse(result);
            var returnCode = doc.RootElement.GetProperty("returnCode").GetString();
            return returnCode;
        }
    }
}
