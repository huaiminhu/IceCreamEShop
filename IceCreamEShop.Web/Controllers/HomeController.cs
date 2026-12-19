using AutoMapper;
using IceCreamEShop.Service.Services.IServices;
using IceCreamEShop.Web.Models;
using IceCreamEShop.Web.ViewModels.Product;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace IceCreamEShop.Web.Controllers
{
    public class HomeController : Controller
    {
        private readonly IProductService _productService;
        private readonly IOrderService _orderService;
        private readonly IMapper _mapper;
        private readonly ILogger<HomeController> _logger;

        public HomeController( 
            IProductService productService,
            IOrderService orderService, 
            IMapper mapper,
            ILogger<HomeController> logger)
        {
            _productService = productService;
            _orderService = orderService;
            _mapper = mapper;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> Index(int? category, int pageNum = 1)
        {
            int pageSize = 20;

            var(dtos, totalCount) = await _productService.GetPageProductsAsync(category, pageNum, pageSize);
            if (dtos == null)
            {
                return NotFound();
            }
            var models = _mapper.Map<List<ProductViewModel>>(dtos);
            ViewBag.Category = category;
            ViewBag.PageNumber = pageNum;
            ViewBag.TotalPages = totalCount / pageSize;
            if (totalCount % pageSize > 0)
            {
                ViewBag.TotalPages += 1;
            }
            return View(models);
        }

        [Authorize(Roles = "EShop_Manager, Sys_Manager")]
        public IActionResult Admin()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
