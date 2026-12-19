using AutoMapper;
using IceCreamEShop.Core.Common;
using IceCreamEShop.Core.DTOs.Product;
using IceCreamEShop.Core.Enums;
using IceCreamEShop.Service.Services.IServices;
using IceCreamEShop.Web.ViewModels.Product;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using static Microsoft.Extensions.Logging.EventSource.LoggingEventSource;

namespace IceCreamEShop.Web.Controllers
{
    public class ProductController : Controller
    {
        private readonly IProductService _productService;
        private readonly IMapper _mapper;
        private readonly IWebHostEnvironment _webHostEnvironment;
        public ProductController(
            IProductService productService, 
            IMapper mapper,
            IWebHostEnvironment webHostEnvironment)
        {
            _productService = productService;
            _mapper = mapper;
            _webHostEnvironment = webHostEnvironment;
        }

        [HttpGet]
        public async Task<IActionResult> DisplayProduct(int id)
        {
            var dto = await _productService.GetProductAsync(id);
            if (dto == null)
            {
                return NotFound("商品不存在！");
            }
            var model = _mapper.Map<DisplayProductViewModel>(dto);
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ProductByCategory([FromBody]string categoryStr, int pageNum = 1)
        {
            int pageSize = 20;
            if(Enum.TryParse<Category>(categoryStr, true, out var category))
            {
                int categoryNum = (int)category;
                var (dtos, totalCount) = await _productService.ProductByCategoryAsync(categoryNum, pageSize, pageNum);
                if (dtos == null)
                {
                    return NotFound();
                }
                var models = _mapper.Map<List<ProductViewModel>>(dtos);
                ViewBag.TotalCount = totalCount;
                ViewBag.PageNumber = pageNum;
                return Json(new { model = models });
            }
            else
            {
                return BadRequest();
            }
        }

        [HttpGet]
        [Authorize(Roles = "EShop_Manager")]
        public async Task<IActionResult> ProductInfo(int id)
        {
            var dto = await _productService.GetProductAsync(id);
            if(dto == null)
            {
                return NotFound("商品不存在！");
            }
            var model = _mapper.Map<ProductViewModel>(dto);
            return View(model);
        }

        [HttpGet]
        [Authorize(Roles = "EShop_Manager")]
        public IActionResult CreateProduct()
        {
            return View();
        }

        [HttpPost]
        [Authorize(Roles = "EShop_Manager")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateProduct(CreateProductViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            using var stream = model.ProductPic?.OpenReadStream();
            var completeUrl = await UploadPicture.GetUrlAsync(stream, model.ProductPic?.FileName, _webHostEnvironment.WebRootPath);
            var dto = _mapper.Map<ProductDto>(model);
            dto.ProductPicUrl = completeUrl;
            var request = await _productService.CreateProductAsync(dto);
            if (request == 0)
            {
                return BadRequest("商品新增失敗！");
            }
            return RedirectToAction("ProductInfo", new { id = request }); 
        }

        [HttpPost]
        [Authorize(Roles = "EShop_Manager")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateProduct(UpdateProductViewModel model) 
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            using var stream = model.ProductPic?.OpenReadStream();
            var completeUrl = await UploadPicture.GetUrlAsync(stream, model.ProductPic?.FileName, _webHostEnvironment.WebRootPath);
            var dto = _mapper.Map<UpdateProductDto>(model);
            dto.ProductPicUrl = completeUrl;
            var request = await _productService.UpdateProductAsync(dto);
            if(request == 0)
            {
                return BadRequest("更新失敗！");
            }
            return Json(new { newPicUrl = completeUrl, message = "更新成功！" });
        }

        [HttpPost]
        [Authorize(Roles = "EShop_Manager")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteProduct(int productId) 
        {
            var result = await _productService.DeleteProductAsync(productId);
            if(result == 0)
            {
                return BadRequest("此商品已被刪除或不存在，請重新整理頁面。");
            }
            return Json(new { message = "刪除成功！" });
        }
    }
}
