using AutoMapper;
using IceCreamEShop.Core.Common;
using IceCreamEShop.Core.DTOs.Order;
using IceCreamEShop.Core.Entities;
using IceCreamEShop.Core.Interfaces;
using IceCreamEShop.Service.Services.IServices;
using Microsoft.Extensions.Options;

namespace IceCreamEShop.Service.Services
{
    public class OrderService : IOrderService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly HttpClient _httpClient;
        private readonly LinePaySettings _settings;
        public OrderService(IUnitOfWork unitOfWork, 
            IMapper mapper,
            HttpClient httpClient, 
            IOptions<LinePaySettings> settings)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _httpClient = httpClient;
            _settings = settings.Value;
        }

        public async Task<int> CancelOrderAsync(int orderId)
        {
            var result = await _unitOfWork.OrderInfos.CancelOrderAsync(orderId);
            return result;
        }

        public async Task<int> CreateOrderAsync(CreateOrderDto dto)
        {
            var order = _mapper.Map<OrderInfo>(dto);
            foreach (var oit in dto.OrderItems)
            {
                var product = await _unitOfWork.Products.GetForUpdateAsync(oit.ProductId);
                if (product != null)
                {
                    product.Quantity -= oit.Quantity;
                    product.UpdatedAt = DateTime.UtcNow;
                    _unitOfWork.Products.Update(product);
                }
            }
            _unitOfWork.OrderInfos.Create(order);
            var result = await _unitOfWork.CompleteAsync();
            if(result == 0)
            {
                return 0;
            }
            await _unitOfWork.ShoppingCarts.ClearCartAsync(order.UserAccountId);
            return order.OrderInfoId;
        }

        public async Task<List<GetOrderItemDto>> GetOrderInfoAsync(int orderId)
        {
            var dtos = await _unitOfWork.OrderItems.GetItemsByOrderIdAsync(orderId);
            return dtos;
        }

        public async Task<List<UserOrderDto>> GetUserOrdersAsync(int userId)
        {
            var orders = await _unitOfWork.OrderInfos.GetByUserIdAsync(userId);
            var dtos = _mapper.Map<List<UserOrderDto>>(orders);
            return dtos;
        }

        public async Task<List<UnpaidOrderDto>> GetUnpaidOrderAsync(string phoneNumber)
        {
            var dto = await _unitOfWork.OrderInfos.GetByPhoneNumberAsync(phoneNumber);
            return dto;
            //if(order != null)
            //{
            //    var dto = _mapper.Map<List<UnpaidOrderDto>>(order);
            //    return dto;
            //}
            //else 
            //{
            //    return null;
            //}           
        }

        public async Task<int> PayByCashAsync(int orderId)
        {
            var order = await _unitOfWork.OrderInfos.GetForUpdateAsync(orderId);
            if(order != null)
            {
                order.PaymentStatus = 1;
                _unitOfWork.OrderInfos.Update(order);
                return await _unitOfWork.CompleteAsync();
            }
            return 0;
        }
        public async Task<string?> PaymentRequestAsync(string provider, PaymentRequestDto dto)
        {
            dto.RedirectUrls.ConfirmUrl = "https://localhost:44347/Order/LinePayConfirm";
            dto.RedirectUrls.CancelUrl = "https://localhost:44347/Order/OrderCreated";
            var orderId = int.Parse(dto.OrderId);
            var order = await _unitOfWork.OrderInfos.GetForUpdateAsync(orderId);
            if (order == null)
            {
                return null;
            }

            if (provider == "Line Pay")
            {
                return await PayWithLinePay.PayAsync(_httpClient, _settings, dto);
            }
            else if (provider == "Cash")
            {   
                order.PaymentProvider = "Cash";
                _unitOfWork.OrderInfos.Update(order);
                await _unitOfWork.CompleteAsync();
                return "Unpaid";
            }
            return null;
        }

        public async Task<bool> ConfirmPaymentAsync(LinePayConfirmDto dto)
        {
            var order = await _unitOfWork.OrderInfos.GetForUpdateAsync(dto.OrderId);
            if (order == null)
            {
                return false;
            }
            var returnCode = await PayWithLinePay.ComfirmAsync(_httpClient, _settings, order, dto);
            if (returnCode == "0000")
            {
                order.PaymentProvider = "Line Pay";
                order.PaymentStatus = 1;
                _unitOfWork.OrderInfos.Update(order);
                return await _unitOfWork.CompleteAsync() > 0;
            }
            return false;
        }
    }
}