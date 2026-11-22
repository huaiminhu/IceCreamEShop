using AutoMapper;
using IceCreamEShop.Core.DTOs.Order;
using IceCreamEShop.Service.Services.IServices;
using IceCreamEShop.Web.ViewModels.Order;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace IceCreamEShop.Web.Controllers
{
    public class OrderController : Controller
    {
        private readonly IOrderService _orderService;
        private readonly IShoppingCartService _shoppingCartService;
        private readonly IMapper _mapper;
        public OrderController(IOrderService orderService, 
            IShoppingCartService shoppingCartService, 
            IMapper mapper)
        {
            _orderService = orderService;
            _shoppingCartService = shoppingCartService;
            _mapper = mapper;
        }

        [HttpPost]
        [Authorize(Roles ="General_User")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateOrder([FromBody]CreateOrderViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            if (!int.TryParse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value, out int userId))
            {
                return BadRequest();
            }
            var cart = await _shoppingCartService.GetCartAsync(userId);
            if (cart == null)
            {
                return BadRequest("訂單建立失敗！");
            }

            var orderDto = _mapper.Map<CreateOrderDto>(model);
            orderDto.UserAccountId = userId;
            orderDto.PaymentAmount = cart.TotalPrice;
            var result = await _orderService.CreateOrderAsync(orderDto);
            if(result == 0)
            {
                return BadRequest("訂單建立失敗！");
            }
            return Json(new { orderId = result, message = "訂單建立成功！" });
        }

        [HttpGet]
        [Authorize(Roles = "General_User")]
        public async Task<IActionResult> OrderCreated(int id)
        {
            var dto = await _orderService.GetOrderInfoAsync(id);
            if (dto == null)
            {
                return NotFound();
            }
            var model = _mapper.Map<List<GetOrderItemViewModel>>(dto);
            return View(model);
        }

        [HttpPost]
        [Authorize(Roles ="General_User")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CancelOrder(int orderId)
        {
            var result = await _orderService.CancelOrderAsync(orderId);
            if (result == 0) 
            {
                return BadRequest("訂單取消失敗！");
            }
            return Json(new { successful = true, message = "取消成功" });
        }

        [HttpPost]
        [Authorize(Roles ="General_User")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Payment([FromBody]PaymentRequestViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest();
            }
            var orderId = int.Parse(model.OrderId);
            var order = await _orderService.GetOrderInfoAsync(orderId);
            if (order == null)
            {
                return BadRequest();
            }
            var dto = _mapper.Map<PaymentRequestDto>(model);
            var amount = order.First();
            dto.Amount = amount.PaymentAmount;
            if(dto.Packages != null)
            {
                foreach (var package in dto.Packages)
                {
                    package.Amount = amount.PaymentAmount;
                }
            }
            var result = await _orderService.PaymentRequestAsync(model.Provider, dto);
            if(result == "Unpaid")
            {
                return Json(new { message = "請找店員結帳" });
            }else if(result == null)
            {
                return BadRequest();
            }
            return Json(new { redirectUrl = result });
        }

        [HttpGet]
        [Authorize(Roles = "General_User")]
        public async Task<IActionResult> LinePayConfirm([FromQuery] LinePayConfirmViewModel model)
        {
            var dto = _mapper.Map<LinePayConfirmDto>(model);
            var isSuccess = await _orderService.ConfirmPaymentAsync(dto);

            if (isSuccess)
            {
                return RedirectToAction("OrderFinished", new { id = dto.OrderId });
            }
            return Json(new { message = "付款失敗！" });
        }

        [HttpPost]
        [Authorize(Roles ="EShop_Manager")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> PayByCash(int orderId)
        {
            var result = await _orderService.PayByCashAsync(orderId);
            if(result > 0)
            {
                return Json(new { message = "付款成功！" });
            }
            return BadRequest("付款失敗！");
        }

        [HttpGet]
        [Authorize(Roles = "General_User, EShop_Manager")]
        public IActionResult OrderFinished(int id)
        {
            return View();
        }

        [HttpGet]
        [Authorize(Roles ="EShop_Manager")]
        public async Task<IActionResult> DisplayUnpaidOrder(string phoneNumber)
        {
            var dto = await _orderService.GetUnpaidOrderAsync(phoneNumber);
            if(dto == null)
            {
                return NotFound();
            }
            var model = _mapper.Map<List<UnpaidOrderViewModel>>(dto);
            return Ok(model);
        }

        [HttpGet]
        [Authorize(Roles ="General_User")]
        public async Task<IActionResult> MyOrders()
        {
            if (int.TryParse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier).Value, out int userId))
            {
                var dtos = await _orderService.GetUserOrdersAsync(userId);
                var models = _mapper.Map<List<UserOrderViewModel>>(dtos);
                return View(models);
            }
            return View();
        }
    }
}
