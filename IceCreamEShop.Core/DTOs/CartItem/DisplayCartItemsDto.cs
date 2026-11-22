using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IceCreamEShop.Core.DTOs.CartItem
{
    public class DisplayCartItemsDto
    {
        public List<GetCartItemDto> Items { get; set; } = null!;
        public int TotalPrice { get; set; }
    }
}
