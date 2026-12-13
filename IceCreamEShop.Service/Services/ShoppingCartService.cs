using AutoMapper;
using IceCreamEShop.Core.DTOs.CartItem;
using IceCreamEShop.Core.Entities;
using IceCreamEShop.Core.Interfaces;
using IceCreamEShop.Service.Services.IServices;

namespace IceCreamEShop.Service.Services
{
    public class ShoppingCartService : IShoppingCartService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        public ShoppingCartService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }
        public async Task<int> AddItemToCartAsync(int userAccountId, CreateItemDto dto)
        {
            var cart = await _unitOfWork.ShoppingCarts.GetByAccountIdAsync(userAccountId);
            var cartItem = _mapper.Map<CartItem>(dto);
            if(cart == null)
            {
                var newCart = new ShoppingCart { UserAccountId = userAccountId };
                cartItem.ShoppingCart = newCart;
                _unitOfWork.ShoppingCarts.Create(newCart);
            }
            else
            {
                cartItem.ShoppingCartId = cart.ShoppingCartId;
            }

            var itemInCart = await _unitOfWork.CartItems.GetForUpdateAsync(cartItem.ShoppingCartId, cartItem.ProductId);
            if(itemInCart == null)
            {
                _unitOfWork.CartItems.Create(cartItem);
            }
            else
            {
                itemInCart.Quantity += cartItem.Quantity;
                _unitOfWork.CartItems.Update(itemInCart);
            }

            var result = await _unitOfWork.CompleteAsync();
            if(result < 1)
            {
                return 0;
            }
            return result;
        }

        public async Task<DisplayCartItemsDto> GetCartAsync(int userAccountId)
        {
            var items = await _unitOfWork.CartItems.GetItemsAsync(userAccountId);
            var totalPrice = 0;
            foreach(var it in items)
            {
                totalPrice += it.Quantity * it.ProductPrice;
            }
            var dto = new DisplayCartItemsDto { Items = items, TotalPrice = totalPrice };
            return dto;

            //var cart = await _unitOfWork.ShoppingCarts.GetByAccountIdAsync(userAccountId);
            //if(cart == null)
            //{
            //    return null;
            //}
            //var cartItems = await _unitOfWork.CartItems.GetItemsByCartAsync(cart.ShoppingCartId);
            //if(cartItems == null)
            //{
            //    return null;
            //}
            //var cartItemsDto = new List<DisplayItemDto>();
            //int totalPrice = 0;
            //foreach (var it in cartItems)
            //{
            //    var product = await _unitOfWork.Products.GetByIdAsync(it.ProductId);
            //    if (product == null)
            //    {
            //        return null;
            //    }
            //    var dto = new DisplayItemDto();
            //    var productDto = _mapper.Map<ProductDto>(product);
            //    dto.DisplayedItem = productDto;
            //    dto.ItemQuantity = it.Quantity;
            //    totalPrice += (it.Quantity * productDto.ProductPrice);
            //    cartItemsDto.Add(dto);
            //}
            //var cartDto = _mapper.Map<GetCartDto>(cart);
            //cartDto.CartItems = cartItemsDto;
            //cartDto.TotalPrice = totalPrice;
            //return cartDto;
        }

        public async Task<int> PutItemsAwayFromCartAsync(int userAccountId, List<RemoveItemDto> dto)
        {
            var cart = await _unitOfWork.ShoppingCarts.GetByAccountIdAsync(userAccountId);
            if (cart == null)
            {
                return 0;
            }
            
            foreach(var it in dto)
            {
                var cartItem = await _unitOfWork.CartItems.GetForUpdateAsync(cart.ShoppingCartId, it.ProductId);
                if(cartItem == null)
                {
                    return 0;
                }
                _unitOfWork.CartItems.Delete(cartItem);
            }
            var result = await _unitOfWork.CompleteAsync();
            if(result == 0)
            {
                return -1;
            }
            var items = await _unitOfWork.CartItems.GetItemsAsync(userAccountId);
            var totalPrice = 0;
            foreach (var it in items)
            {
                totalPrice += it.Quantity * it.ProductPrice;
            }

            return totalPrice;
        }

        public async Task<int> ClearCartAsync(int userAccountId)
        {
            var result = await _unitOfWork.ShoppingCarts.ClearCartAsync(userAccountId);
            return result;
            //var cart = await _unitOfWork.ShoppingCarts.GetForUpdateAsync(userAccountId);
            //if(cart == null)
            //{
            //    return 0;
            //}
            //_unitOfWork.CartItems.DeleteItems(cart.CartItems);
            //_unitOfWork.ShoppingCarts.Delete(cart);
            //return await _unitOfWork.CompleteAsync();
        }
    }
}
