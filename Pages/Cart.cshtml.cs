using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using EcommerceCart.Models;
using EcommerceCart.Services;

namespace EcommerceCart.Pages
{
    public class CartModel : PageModel
    {
        private readonly CartService _cartService;

        public CartModel(CartService cartService)
        {
            _cartService = cartService;
        }

        public List<CartItem> CartItems { get; set; } = new();
        public decimal CartTotal { get; set; }

        public void OnGet()
        {
            CartItems = _cartService.GetCartFromCookie(Request.Cookies);
            CartTotal = _cartService.GetCartTotal(CartItems);
        }

        public IActionResult OnPostUpdateQuantity(int productId, int quantity)
        {
            var cart = _cartService.GetCartFromCookie(Request.Cookies);
            _cartService.UpdateQuantity(cart, productId, quantity);
            _cartService.SaveCartToCookie(Response.Cookies, cart);
            
            return RedirectToPage();
        }

        public IActionResult OnPostRemoveItem(int productId)
        {
            var cart = _cartService.GetCartFromCookie(Request.Cookies);
            _cartService.RemoveFromCart(cart, productId);
            _cartService.SaveCartToCookie(Response.Cookies, cart);
            
            TempData["Message"] = "Item removed from cart";
            return RedirectToPage();
        }

        public IActionResult OnPostClearCart()
        {
            _cartService.ClearCart(Response.Cookies);
            TempData["Message"] = "Cart cleared";
            return RedirectToPage();
        }
    }
}
